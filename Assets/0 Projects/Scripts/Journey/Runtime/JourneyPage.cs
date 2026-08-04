using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    public class JourneyPage : SlidePage
    {
        [Header("Config")]
        [SerializeField] private JourneyItem _itemPrefab;
        [SerializeField] private float _tweenDuration = 0.3f;

        [Header("Common")]
        [SerializeField] private ScrollRect _scrollView;
        [SerializeField] private Button _topButton;
        [SerializeField] private Button _bottomButton;
        [SerializeField] private GameObject blockRayCast;

        [Inject] private readonly IJourneyController _journeyController;

        private int _poolSize;
        private const int DEFAULT_POOL_SIZE = 20;                 // Số item được pool
        private const float BUFFER_MULTIPLIER = 1f;     // Buffer khi recycle
        private const float AVG_ITEM_HEIGHT = 350f;       // Estimate cho content size (scrollbar)

        // Pool & active items
        private Queue<JourneyItem> _itemPool = new();
        private Dictionary<int, JourneyItem> _activeItems = new();  // dataIndex → item
        private Dictionary<int, float> _itemHeights = new();        // dataIndex → height thực
        private Dictionary<int, float> _itemPositions = new();      // dataIndex → bottomY (content-space)

        // Range item đang active [_minIndex, _maxIndex]
        private int _minIndex = 0;
        private int _maxIndex = -1;

        private float _viewportHeight;

        private int _cachedLevel = -1;                              // userLevel lần Refresh trước (-1 = chưa cache)
        private Dictionary<int, float> _targetProgress = new();  // dataIndex → target fillAmount

        // Guard: chặn CheckItemRecycling trong lúc đang reset/layout toàn bộ,
        // tránh trường hợp content.anchoredPosition còn cũ (lệch xa) khiến
        // toàn bộ item vừa spawn bị hiểu nhầm là ngoài viewport và bị recycle hết.
        // Depth thay vì bool: ScrollToItem gọi JumpToIndex từ trong block đã guard của
        // InitialLayout, nên finally của hàm trong sẽ xoá guard của hàm ngoài nếu dùng bool.
        private int _layoutDepth;
        private bool IsLayouting => _layoutDepth > 0;

        // Chặn CheckItemRecycling tự gọi lại chính nó (xem chú thích ở hàm đó).
        private bool _inRecycleCheck;
        
        private Coroutine _animationRoutine;
        private Coroutine _sliderRoutine;
        private Tweener _scrollTween;

        private void Start()
        {
            _viewportHeight = _scrollView.viewport.rect.height;
            _topButton.onClick.AddListener(ScrollToTop);
            _bottomButton.onClick.AddListener(ScrollToBottom);
            _scrollView.onValueChanged.AddListener(OnValueChanged);

            // Content: anchor/pivot ở đáy
            var content = _scrollView.content;
            content.anchorMin = new Vector2(0, 0);
            content.anchorMax = new Vector2(1, 0);
            content.pivot = new Vector2(0.5f, 0);

            // Chỉ là prewarm. Window thật được tính lại ở InitialLayout/JumpToIndex bằng
            // CalculateWindowSize(), vì lúc Start() layout Canvas có thể chưa dựng xong
            // (viewport height = 0) và GetItemFromPool() vẫn Instantiate thêm khi thiếu.
            _poolSize = CalculateWindowSize();
            BuildPool();
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            
            StopAnimationRoutines();
            _animationRoutine = StartCoroutine(DoAnimation());
        }

        private void StopAnimationRoutines()
        {
            if (_sliderRoutine != null)
            {
                StopCoroutine(_sliderRoutine);
                _sliderRoutine = null;
            }

            if (_animationRoutine != null)
            {
                StopCoroutine(_animationRoutine);
                _animationRoutine = null;
            }
        }

        /// Tìm dataIndex của item tương ứng với level hiện tại của user.
        /// Trả về item đầu tiên có displayLevel >= userLevel.
        private int FindCurrentLevelDataIndex()
        {
            int userLevel = UserData.Level;
            var controller = _journeyController;
            var rewards = controller.RewardData.rewards;
            int nonLoopCount = rewards.Length;

            // Scan non-loop (hữu hạn, thường < 500)
            for (int i = 0; i < nonLoopCount; i++)
            {
                int itemLevel = rewards[i] switch
                {
                    LevelRewardJourney lvl => lvl.level,
                    ChapterRewardJourney chap => chap.end,
                    _ => 0
                };

                if (itemLevel >= userLevel)
                    return i;
            }

            // User vượt quá toàn bộ non-loop → tính trực tiếp trong loop
            int lastNonLoopLevel = 0;
            for (int i = nonLoopCount - 1; i >= 0; i--)
            {
                if (rewards[i] is LevelRewardJourney last)
                {
                    lastNonLoopLevel = last.level;
                    break;
                }
            }

            // Loop item level = lastNonLoopLevel + (loopIndex + 1) * 10
            int loopOffset = userLevel - lastNonLoopLevel;
            int loopIndex = Mathf.Max(0, Mathf.CeilToInt(loopOffset / 10f) - 1);
            return Mathf.Min(nonLoopCount + loopIndex, GetTotalRewardCount() - 1);
        }

        // ─── Pool Management ────────────────────────────────────────────────────

        /// <summary>
        /// Số item cần để phủ viewport + buffer hai phía.
        ///
        /// KHÔNG dùng Screen.height: nó là PIXEL còn AVG_ITEM_HEIGHT là CANVAS UNIT.
        /// CanvasScaler ở đây match theo width (ref 1920), nên scaleFactor = screenWidth/1920
        /// và hai đơn vị chỉ trùng nhau khi màn rộng đúng 1920px. Ở tỉ lệ dài (9:21) hay
        /// trong Game view scale nhỏ, phép chia cũ ra số quá bé → window chỉ 1 item.
        /// </summary>
        private int CalculateWindowSize()
        {
            float viewportHeight = _viewportHeight > 0f ? _viewportHeight : ViewportHeightNow();
            if (viewportHeight <= 0f)
                return DEFAULT_POOL_SIZE;

            // CheckItemRecycling giữ item trong khoảng viewport + buffer mỗi phía.
            float span = viewportHeight * (1f + 2f * BUFFER_MULTIPLIER);
            return Mathf.Max(3, Mathf.CeilToInt(span / AVG_ITEM_HEIGHT) + 2);
        }

        private float ViewportHeightNow()
        {
            if (_scrollView == null)
                return 0f;

            RectTransform viewport = _scrollView.viewport != null
                ? _scrollView.viewport
                : (RectTransform)_scrollView.transform;

            return viewport.rect.height;
        }

        private void BuildPool()
        {
            for (int i = 0; i < (_poolSize > 0 ? _poolSize : DEFAULT_POOL_SIZE); i++)
            {
                var item = Instantiate(_itemPrefab, _scrollView.content);
                item.gameObject.SetActive(false);
                _itemPool.Enqueue(item);
            }
        }

        private JourneyItem GetItemFromPool()
        {
            if (_itemPool.Count > 0)
                return _itemPool.Dequeue();

            // Fallback: tạo thêm nếu pool hết
            var item = Instantiate(_itemPrefab, _scrollView.content);
            return item;
        }

        private void ReturnItemToPool(JourneyItem item)
        {
            item.gameObject.SetActive(false);
            _itemPool.Enqueue(item);
        }

        // ─── Setup & Layout ────────────────────────────────────────────────────

        /// Khởi tạo: recycle hết, spawn window nhỏ quanh focusDataIndex, set content size, scroll
        private void InitialLayout(int focusDataIndex)
        {
            if (_scrollTween != null && _scrollTween.IsActive())
            {
                _scrollTween.Kill();
                _scrollTween = null;
            }

            _layoutDepth++;
            try
            {
                // Refresh viewport height — lần đầu Start() có thể chạy trước khi layout Canvas dựng xong (height = 0).
                _viewportHeight = ViewportHeightNow();

                int total = GetTotalRewardCount();
                focusDataIndex = Mathf.Clamp(focusDataIndex, 0, total - 1);

                // Trả hết item về pool
                foreach (var kvp in _activeItems)
                    ReturnItemToPool(kvp.Value);
                _activeItems.Clear();
                _itemHeights.Clear();
                _itemPositions.Clear();
                _targetProgress.Clear();
                _minIndex = 0;
                _maxIndex = -1;

                // Content size estimate (để scrollbar đúng) — sẽ tinh chỉnh khi cuộn
                _scrollView.content.sizeDelta = new Vector2(_scrollView.content.sizeDelta.x, total * AVG_ITEM_HEIGHT);

                // Spawn window nhỏ quanh focusDataIndex
                int windowSize = CalculateWindowSize();
                int winStart = Mathf.Max(0, focusDataIndex - windowSize / 2);
                int winEnd = Mathf.Min(total - 1, winStart + windowSize - 1);
                winStart = Mathf.Max(0, winEnd - windowSize + 1);

                // Tính bottomY của winStart dựa trên estimate
                float startY = winStart * AVG_ITEM_HEIGHT;
                SpawnRange(winStart, winEnd, startY);
                ScrollToItem(focusDataIndex);
            }
            finally
            {
                _layoutDepth--;
            }

            // Guard ở trên nuốt onValueChanged do ApplyScrollToCenterItem kích, mà chính
            // event đó trước đây là thứ (tình cờ) gọi CheckItemRecycling để nới window cho
            // đủ viewport. Phải gọi tay sau khi nhả guard, không thì window đứng nguyên ở
            // đúng windowSize vừa spawn.
            CheckItemRecycling();
            UpdateBottomButtonVisibility();
        }

        /// Spawn các item [startIndex, endIndex] lên content, bắt đầu từ startY
        private void SpawnRange(int startIndex, int endIndex, float startY)
        {
            int claimedIndex = UserData.Data.journeyRewardClaimed;
            float currentY = startY;

            for (int dataIndex = startIndex; dataIndex <= endIndex; dataIndex++)
            {
                if (_activeItems.ContainsKey(dataIndex)) continue;

                var item = GetItemFromPool();
                var rt = item.RectTransform;
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(1, 0);
                rt.pivot = new Vector2(0.5f, 0);

                item.gameObject.SetActive(true);

                RewardJourney reward = _journeyController.GetRewardJourney(dataIndex);
                bool isClaim = dataIndex < claimedIndex;
                item.ItemIndex = dataIndex;
                float target = item.SetUp(reward, dataIndex, isClaim, _cachedLevel);
                _targetProgress[dataIndex] = target;

                // Rebuild để ContentSizeFitter ra height thực
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

                float h = rt.rect.height;
                _itemHeights[dataIndex] = h;
                _itemPositions[dataIndex] = currentY;
                rt.anchoredPosition = new Vector2(0, currentY);

                _activeItems[dataIndex] = item;
                currentY += h;
            }

            // Re-sort tất cả items theo Y position sau khi spawn batch
            ReSortAllItemsByPosition();

            // Cập nhật _minIndex / _maxIndex
            if (_activeItems.Count > 0)
            {
                _minIndex = startIndex < _minIndex ? startIndex : _minIndex;
                _maxIndex = endIndex > _maxIndex ? endIndex : _maxIndex;
                if (!_activeItems.ContainsKey(_minIndex))
                {
                    _minIndex = startIndex;
                }
                if (!_activeItems.ContainsKey(_maxIndex))
                {
                    _maxIndex = endIndex;
                }
            }
        }

        // ─── Recycling ─────────────────────────────────────────────────────────

        /// <summary>
        /// Hàm này tự gọi lại chính nó qua 2 đường: SpawnSingle → ForceRebuildLayoutImmediate
        /// → ScrollRect kích onValueChanged, và self-heal → InitialLayout → fill. Vòng lồng
        /// đó sửa _minIndex/_maxIndex/_activeItems ngay dưới chân vòng while đang chạy, nên
        /// phải chặn re-entrancy.
        /// </summary>
        private void CheckItemRecycling()
        {
            if (IsLayouting || _inRecycleCheck) return;

            _inRecycleCheck = true;
            try
            {
                RecycleAndFill();
            }
            finally
            {
                _inRecycleCheck = false;
            }
        }

        private void RecycleAndFill()
        {
            if (_activeItems.Count == 0)
            {
                RebuildWindowFromScrollPosition();
                return;
            }

            float viewportBottomY = -_scrollView.content.anchoredPosition.y;
            float viewportTopY = viewportBottomY + _viewportHeight;
            float buffer = _viewportHeight * BUFFER_MULTIPLIER;
            int total = GetTotalRewardCount();

            // ── Advance _minIndex/_maxIndex đến active item gần nhất (tránh desync) ──
            while (_minIndex <= _maxIndex && !_activeItems.ContainsKey(_minIndex)) _minIndex++;
            while (_maxIndex >= _minIndex && !_activeItems.ContainsKey(_maxIndex)) _maxIndex--;

            if (_minIndex > _maxIndex || _activeItems.Count == 0) return;

            // ── Recycle item dưới màn hình ────────────────────────────────────
            while (_activeItems.ContainsKey(_minIndex) && _itemPositions[_minIndex] + _itemHeights[_minIndex] < viewportBottomY - buffer)
            {
                ReturnItemToPool(_activeItems[_minIndex]);
                _activeItems.Remove(_minIndex);
                _minIndex++;
            }

            // ── Recycle item trên màn hình ────────────────────────────────────
            while (_activeItems.ContainsKey(_maxIndex) && _itemPositions[_maxIndex] > viewportTopY + buffer)
            {
                ReturnItemToPool(_activeItems[_maxIndex]);
                _activeItems.Remove(_maxIndex);
                _maxIndex--;
            }
            
            if (_activeItems.Count == 0)
            {
                RebuildWindowFromScrollPosition();
                return;
            }

            if (!_activeItems.ContainsKey(_minIndex) || !_activeItems.ContainsKey(_maxIndex)) return;

            // ── Spawn thêm phía trên nếu gần top viewport ────────────────────
            while (_maxIndex + 1 < total && _itemPositions[_maxIndex] + _itemHeights[_maxIndex] < viewportTopY + buffer)
            {
                float startY = _itemPositions[_maxIndex] + _itemHeights[_maxIndex];
                SpawnSingle(_maxIndex + 1, startY);
                _maxIndex++;
            }

            // ── Spawn thêm phía dưới nếu gần bottom viewport ─────────────────
            while (_minIndex - 1 >= 0 && _itemPositions[_minIndex] > viewportBottomY - buffer)
            {
                int prev = _minIndex - 1;
                // Spawn tạm ở y=0 để lấy height thực
                float h = SpawnSingle(prev, 0f);
                float newY = _itemPositions[_minIndex] - h;

                // Item đầu tiên (index 0) phải nằm đúng y=0. Sai lệch ở đây là do
                // startY ban đầu (InitialLayout) chỉ là ước tính (AVG_ITEM_HEIGHT), lệch tích lũy
                // với height thực. Dịch toàn bộ active items + content để bù trừ, giữ nguyên hình ảnh trên màn hình.
                if (prev == 0 && !Mathf.Approximately(newY, 0f))
                {
                    float delta = -newY;
                    ShiftActiveItems(delta);
                    newY = 0f;
                }

                _itemPositions[prev] = newY;
                _activeItems[prev].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, newY);
                _minIndex = prev;
            }
        }
        
        private void RebuildWindowFromScrollPosition()
        {
            float viewportBottomY = -_scrollView.content.anchoredPosition.y;
            int total = GetTotalRewardCount();
            int approxIndex = Mathf.Clamp(
                Mathf.FloorToInt(viewportBottomY / AVG_ITEM_HEIGHT), 0, total - 1);

            InitialLayout(approxIndex);
        }

        /// Dịch toàn bộ item đang active (và content scroll) theo delta để bù sai lệch tích lũy từ ước tính height.
        /// Giữ nguyên vị trí hiển thị trên màn hình.
        private void ShiftActiveItems(float delta)
        {
            foreach (var kvp in _activeItems)
            {
                int idx = kvp.Key;
                _itemPositions[idx] += delta;
                var rt = kvp.Value.GetComponent<RectTransform>();
                var pos = rt.anchoredPosition;
                pos.y += delta;
                rt.anchoredPosition = pos;
            }

            var contentPos = _scrollView.content.anchoredPosition;
            contentPos.y -= delta;
            _scrollView.content.anchoredPosition = contentPos;
        }

        /// Spawn đúng 1 item tại startY, trả về height thực
        private float SpawnSingle(int dataIndex, float startY)
        {
            if (_activeItems.ContainsKey(dataIndex))
                return _itemHeights.ContainsKey(dataIndex) ? _itemHeights[dataIndex] : 0f;

            int claimedIndex = UserData.Data.journeyRewardClaimed;
            var item = GetItemFromPool();
            var rt = item.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);

            item.gameObject.SetActive(true);

            RewardJourney reward = _journeyController.GetRewardJourney(dataIndex);
            bool isClaim = dataIndex < claimedIndex;
            item.ItemIndex = dataIndex;
            float target = item.SetUp(reward, dataIndex, isClaim, _cachedLevel);
            _targetProgress[dataIndex] = target;

            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

            float h = rt.rect.height;
            _itemHeights[dataIndex] = h;
            _itemPositions[dataIndex] = startY;
            rt.anchoredPosition = new Vector2(0, startY);
            _activeItems[dataIndex] = item;
            // Re-sort khi spawn single (có thể spawn vào giữa items cũ)
            ReSortAllItemsByPosition();

            return h;
        }

        // ─── Scroll ────────────────────────────────────────────────────────────

        private void ScrollToCurrent()
        {
            InitialLayout(FindCurrentLevelDataIndex());
        }

        private void ScrollToTop()
        {
            TweenToTarget(FindCurrentLevelDataIndex());
        }

        private void ScrollToBottom()
        {
            TweenToTarget(0);
        }

        private float GetTargetAnchoredPositionY(int dataIndex)
        {
            float itemBottomY = _itemPositions.TryGetValue(dataIndex, out float pos) ? pos : dataIndex * AVG_ITEM_HEIGHT;
            float itemHeight = _itemHeights.TryGetValue(dataIndex, out float h) ? h : AVG_ITEM_HEIGHT;
            float itemCenterY = itemBottomY + itemHeight * 0.5f;

            float targetScrollY = itemCenterY - _viewportHeight * 0.5f;
            float contentHeight = _scrollView.content.rect.height;
            float maxScroll = Mathf.Max(0, contentHeight - _viewportHeight);
            targetScrollY = Mathf.Clamp(targetScrollY, 0, maxScroll);

            return -targetScrollY;
        }

        private void TweenToTarget(int dataIndex)
        {
            int total = GetTotalRewardCount();
            dataIndex = Mathf.Clamp(dataIndex, 0, total - 1);

            float targetY = GetTargetAnchoredPositionY(dataIndex);

            if (Mathf.Approximately(_scrollView.content.anchoredPosition.y, targetY))
            {
                return;
            }

            _scrollView.StopMovement();

            if (_scrollTween != null && _scrollTween.IsActive())
            {
                _scrollTween.Kill();
            }

            var originalMovementType = _scrollView.movementType;
            _scrollView.movementType = ScrollRect.MovementType.Clamped;

            _scrollTween = _scrollView.content.DOAnchorPosY(targetY, _tweenDuration)
                .SetEase(Ease.OutCubic)
                .OnUpdate(() =>
                {
                    CheckItemRecycling();

                    if (_activeItems.ContainsKey(dataIndex))
                    {
                        float exactTargetY = GetTargetAnchoredPositionY(dataIndex);
                        if (!Mathf.Approximately(targetY, exactTargetY))
                        {
                            targetY = exactTargetY;
                            _scrollTween.ChangeEndValue(targetY, false);
                        }
                    }
                })
                .OnComplete(() =>
                {
                    _scrollView.movementType = originalMovementType;
                    _scrollTween = null;
                })
                .OnKill(() =>
                {
                    _scrollView.movementType = originalMovementType;
                });
        }

        private void UpdateBottomButtonVisibility()
        {
            if (_scrollView == null || _bottomButton == null) return;
            bool isAtBottom = _scrollView.content.anchoredPosition.y >= 0 ;
            _bottomButton.gameObject.SetActive(!isAtBottom);
        }

        /// Jump đến một vị trí xa — reset pool và spawn lại window quanh dataIndex
        private void JumpToIndex(int dataIndex)
        {
            if (_scrollTween != null && _scrollTween.IsActive())
            {
                _scrollTween.Kill();
                _scrollTween = null;
            }

            // Guard giống InitialLayout: hàm này cũng xoá sạch rồi dựng lại toàn bộ item
            // set. Thiếu guard thì SpawnRange (ForceRebuildLayoutImmediate) và
            // ApplyScrollToCenterItem sẽ kích onValueChanged → CheckItemRecycling chạy
            // giữa lúc _itemPositions mới điền một nửa và content.anchoredPosition còn ở
            // vị trí cũ (lệch xa) → recycle sạch item vừa spawn.
            _layoutDepth++;
            try
            {
                // Refresh như InitialLayout: đổi tỉ lệ màn hình lúc page đang mở sẽ làm
                // _viewportHeight cũ sai, kéo theo windowSize và mọi phép tính recycle sai.
                _viewportHeight = ViewportHeightNow();

                int total = GetTotalRewardCount();
                dataIndex = Mathf.Clamp(dataIndex, 0, total - 1);

                // Trả hết item về pool
                foreach (var kvp in _activeItems)
                    ReturnItemToPool(kvp.Value);
                _activeItems.Clear();
                _itemHeights.Clear();
                _itemPositions.Clear();
                _targetProgress.Clear();
                _minIndex = 0;
                _maxIndex = -1;

                // Spawn window quanh dataIndex
                int windowSize = CalculateWindowSize();
                int winStart = Mathf.Max(0, dataIndex - windowSize / 2);
                int winEnd = Mathf.Min(total - 1, winStart + windowSize - 1);
                winStart = Mathf.Max(0, winEnd - windowSize + 1);

                float startY = winStart * AVG_ITEM_HEIGHT;
                SpawnRange(winStart, winEnd, startY);

                // Scroll đến item — căn giữa viewport
                if (_itemPositions.ContainsKey(dataIndex))
                    ApplyScrollToCenterItem(dataIndex);
            }
            finally
            {
                _layoutDepth--;
            }

            // Nới window cho đủ viewport — xem chú thích ở InitialLayout.
            CheckItemRecycling();
        }

        private void ScrollToItem(int dataIndex)
        {
            int total = GetTotalRewardCount();
            dataIndex = Mathf.Clamp(dataIndex, 0, total - 1);

            if (_itemPositions.ContainsKey(dataIndex))
            {
                ApplyScrollToCenterItem(dataIndex);
                return;
            }

            JumpToIndex(dataIndex);
        }

        /// Đặt scroll position sao cho item nằm giữa viewport.
        private void ApplyScrollToCenterItem(int dataIndex)
        {
            float itemBottomY = _itemPositions[dataIndex];
            float itemHeight = _itemHeights.TryGetValue(dataIndex, out float h) ? h : AVG_ITEM_HEIGHT;
            float itemCenterY = itemBottomY + itemHeight * 0.5f;

            // targetScrollY = vị trí đáy viewport (content-space) để item center = giữa viewport
            float targetScrollY = itemCenterY - _viewportHeight * 0.5f;

            float contentHeight = _scrollView.content.rect.height;
            float maxScroll = Mathf.Max(0, contentHeight - _viewportHeight);
            targetScrollY = Mathf.Clamp(targetScrollY, 0, maxScroll);

            // Set anchoredPosition trực tiếp thay vì verticalNormalizedPosition —
            // tránh phụ thuộc vào bounds cache của ScrollRect (bị stale khi popup mới mở lại).
            // viewportBottomY = -content.anchoredPosition.y  →  anchoredPosition.y = -targetScrollY
            _scrollView.StopMovement();  // triệt tiêu quán tính + trạng thái kéo còn sót
            var pos = _scrollView.content.anchoredPosition;
            pos.y = -targetScrollY;
            _scrollView.content.anchoredPosition = pos;

            // ScrollRect (MovementType.Elastic) tự chạy LateUpdate mỗi frame, tính lại bounds
            // và nếu thấy vị trí vừa set "lệch" so với bounds nó tự tính (dù rất nhỏ, do sai số
            // làm tròn / rebuild layout chưa kịp ổn định) sẽ tự animate (SmoothDamp) content về
            // vị trí "đúng" theo nó — gây hiệu ứng cuộn dài, giật lag khi mở popup.
            // Fix: chuyển tạm sang Clamped (correction tức thời, không smooth) trong 1 frame,
            // rồi trả lại Elastic để giữ cảm giác bounce khi user tự kéo tay.
            if (_scrollView.movementType == ScrollRect.MovementType.Elastic)
            {
                _scrollView.movementType = ScrollRect.MovementType.Clamped;
                StartCoroutine(RestoreElasticMovementNextFrame());
            }
        }

        private IEnumerator RestoreElasticMovementNextFrame()
        {
            yield return new WaitForEndOfFrame();
            _scrollView.movementType = ScrollRect.MovementType.Elastic;
        }

        public void OnValueChanged(Vector2 value)
        {
            CheckItemRecycling();
            UpdateBottomButtonVisibility();
        }

        // ─── Helper ────────────────────────────────────────────────────────────

        /// Đặt child index của item theo Y position:
        /// item có Y lớn hơn → child index lớn hơn (vẽ sau, hiển thị trên).
        private void UpdateItemChildIndex(int dataIndex)
        {
            if (!_activeItems.TryGetValue(dataIndex, out var item)) return;

            // Đếm số item active có Y nhỏ hơn item này → đó là child index của item này
            float y = _itemPositions.TryGetValue(dataIndex, out float pos) ? pos : 0f;
            int insertIndex = 0;
            foreach (var kvp in _activeItems)
            {
                if (kvp.Key == dataIndex) continue;
                if (_itemPositions.TryGetValue(kvp.Key, out float otherY) && otherY < y)
                    insertIndex++;
            }

            item.transform.SetSiblingIndex(insertIndex);
        }

        /// Re-sort tất cả active items theo Y position (dùng sau khi spawn nhiều items hoặc recycle)
        private void ReSortAllItemsByPosition()
        {
            foreach (var kvp in _activeItems)
            {
                UpdateItemChildIndex(kvp.Key);
            }
        }

        private int GetTotalRewardCount()
        {
            if (_journeyController.RewardDataLoop != null && _journeyController.RewardDataLoop.rewards.Length > 0)
                return 10000;
            return _journeyController.RewardData.rewards.Length;
        }

        IEnumerator DoAnimation()
        {
            blockRayCast.SetActive(true);
            yield return null;
            ScrollToCurrent();
            yield return null;
            CheckItemRecycling();

            int userLevel = UserData.Level;

            // Lần đầu mở popup (chưa có cache): fill đã = target trong SetUp, không cần animate.
            if (_cachedLevel >= 0)
            {
                // Animate từng item trong viewport từ progress@_cachedLevel → progress@userLevel.
                for (int index = _minIndex; index <= _maxIndex; index++)
                {
                    if (!_activeItems.ContainsKey(index)) continue;
                    if (!_targetProgress.TryGetValue(index, out float target)) continue;

                    var animator = _activeItems[index].ActiveAnimation;
                    if (animator == null) continue;

                    _sliderRoutine = StartCoroutine(animator.DoSliderAnimation(target));
                    yield return _sliderRoutine;
                    _sliderRoutine = null;
                }
            }

            _cachedLevel = userLevel;
            blockRayCast.SetActive(false);
            yield return AutoClaimLevelRewards();
            _animationRoutine = null;
        }

        /// Khi vào popup: có ChapterReward pending → show ChapterPopup (nó tự claim cả chapter + level).
        /// Ngược lại nếu có LevelReward → tự động claim luôn.
        private IEnumerator AutoClaimLevelRewards()
        {
            yield return new WaitForSeconds(0.5f);

            // Ưu tiên chapter reward — popup này tự claim cả level reward đi kèm.
            if (_journeyController.PendingChapterReward)
            {
                int chapterIndex = _journeyController.GetPendingChapterIndex();
                if (chapterIndex >= 0)
                {
                    PopupManager.Instance.Show<JourneyRewardChapterPopup>().SetUpReward(chapterIndex);
                }

                yield break;
            }

            if (!_journeyController.PendingLevelReward) yield break;

            var rewards = _journeyController.BuildLevelReward();
            _journeyController.OnClaimReward();

            if (rewards != null && rewards.Count > 0)
            {
                PopupManager.Instance.Show<RewardPopup>().Setup("Journey Rewards!", rewards.ToArray());
                RewardGranter.GrantAll(rewards, VCGames.LiveOps.Analytics.Game.Source.LiveopsEvent);
            }
        }
    }
}
