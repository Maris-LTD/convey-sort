using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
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
        [SerializeField] private MonoBehaviour inputGate;

        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IRewardGranter _rewardGranter;
        [Inject] private readonly IRewardPresenter _rewardPresenter;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IModuleUiRegistry _moduleUi;
        private readonly JourneySave _save = new();

        private int _poolSize;
        private const int DEFAULT_POOL_SIZE = 20;                 // Số item được pool
        private const float BUFFER_MULTIPLIER = 1f;     // Buffer khi recycle
        private const float AVG_ITEM_HEIGHT = 350f;       // Seed estimate, dùng khi chưa đo được item nào

        // Trần số item spawn trong 1 lần RecycleAndFill. Mỗi spawn tốn 1 lần SetUp (TMP text)
        // + có thể 1 ForceRebuildLayoutImmediate, nên fling nhanh mà không cap sẽ dồn 4-5 item
        // vào cùng frame → giật. Phần còn thiếu được fill ở frame sau (onValueChanged vẫn chạy).
        // Các đường dựng lại toàn bộ window (InitialLayout/JumpToIndex/tween xong) truyền
        // UNLIMITED_SPAWN vì lúc đó không có frame sau nào bảo đảm sẽ fill tiếp.
        private const int MAX_SPAWN_PER_FRAME = 2;
        private const int UNLIMITED_SPAWN = int.MaxValue;

        // Sai số cho phép giữa scroll hiện tại và vị trí căn giữa item current level.
        private const float NAV_SNAP_THRESHOLD = 20f;

        private const float MAX_TWEEN_DISTANCE_VIEWPORTS = 1.5f;

        private readonly JourneyItemHeightCache _heightCache = new();

        /// Height dùng để ước lượng vùng chưa spawn. Tự chỉnh theo item đã đo thật, nên window
        /// size / content height / vị trí jump không còn lệch cứng theo AVG_ITEM_HEIGHT.
        private float EstimatedItemHeight
        {
            get
            {
                float avg = _heightCache.Average;
                return avg > 0f ? avg : AVG_ITEM_HEIGHT;
            }
        }

        // Pool & active items
        private Queue<JourneyItem> _itemPool = new();
        private Dictionary<int, JourneyItem> _activeItems = new();  // dataIndex → item
        private Dictionary<int, float> _itemHeights = new();        // dataIndex → height thực
        private Dictionary<int, float> _itemPositions = new();      // dataIndex → bottomY (content-space)

        // Range item đang active [_minIndex, _maxIndex]
        private int _minIndex = 0;
        private int _maxIndex = -1;

        private float _viewportHeight;
        private float _contentAnchoredX;

        private int _cachedLevel = -1;                              // userLevel lần Refresh trước (-1 = chưa cache)
        private int _currentLevelIndex = -1;                        // cache FindCurrentLevelDataIndex (-1 = chưa cache)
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

        protected override void Awake()
        {
            base.Awake();
            _moduleUi?.RegisterPage(JourneyIds.Page, this);
        }

        private void OnDestroy()
        {
            _moduleUi?.UnregisterPage(JourneyIds.Page, this);
        }

        private void Start()
        {
            _viewportHeight = _scrollView.viewport.rect.height;
            _topButton.onClick.AddListener(ScrollToTop);
            _bottomButton.onClick.AddListener(ScrollToBottom);
            _scrollView.onValueChanged.AddListener(OnValueChanged);

            // Content: anchor/pivot ở đáy
            var content = _scrollView.content;
            var contentAnchorMin = content.anchorMin;
            var contentAnchorMax = content.anchorMax;
            var contentPivot = content.pivot;
            contentAnchorMin.y = 0f;
            contentAnchorMax.y = 0f;
            contentPivot.y = 0f;
            content.anchorMin = contentAnchorMin;
            content.anchorMax = contentAnchorMax;
            content.pivot = contentPivot;
            _contentAnchoredX = content.anchoredPosition.x;

            // Chỉ là prewarm. Window thật được tính lại ở InitialLayout/JumpToIndex bằng
            // CalculateWindowSize(), vì lúc Start() layout Canvas có thể chưa dựng xong
            // (viewport height = 0) và GetItemFromPool() vẫn Instantiate thêm khi thiếu.
            _poolSize = CalculateWindowSize();
            BuildPool();
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);

            _currentLevelIndex = -1;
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

        /// Cache vì UpdateNavButtonsVisibility chạy mỗi frame scroll, còn FindCurrentLevelDataIndex
        /// phải quét mảng rewards. Invalidate ở Show() (level có thể đã đổi giữa 2 lần mở page).
        private int CurrentLevelIndex
        {
            get
            {
                if (_currentLevelIndex < 0)
                    _currentLevelIndex = FindCurrentLevelDataIndex();
                return _currentLevelIndex;
            }
        }

        /// Tìm dataIndex của item tương ứng với level hiện tại của user.
        /// Trả về item đầu tiên có displayLevel >= userLevel.
        private int FindCurrentLevelDataIndex()
        {
            int userLevel = _userData.Level;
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
            int lastNonLoopLevel = JourneyLevelMath.LastNonLoopLevel;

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
            return Mathf.Max(3, Mathf.CeilToInt(span / EstimatedItemHeight) + 2);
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
                _heightCache.InvalidateIfWidthChanged(_scrollView.content.rect.width);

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

                // Content size estimate (để scrollbar đúng) — UpdateContentSizeEstimate tinh chỉnh khi cuộn
                _scrollView.content.sizeDelta = new Vector2(_scrollView.content.sizeDelta.x, total * EstimatedItemHeight);

                // Spawn window nhỏ quanh focusDataIndex
                int windowSize = CalculateWindowSize();
                int winStart = Mathf.Max(0, focusDataIndex - windowSize / 2);
                int winEnd = Mathf.Min(total - 1, winStart + windowSize - 1);
                winStart = Mathf.Max(0, winEnd - windowSize + 1);

                // Tính bottomY của winStart dựa trên estimate
                float startY = winStart * EstimatedItemHeight;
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
            CheckItemRecycling(UNLIMITED_SPAWN);
            UpdateNavButtonsVisibility();
        }

        /// Spawn các item [startIndex, endIndex] lên content, bắt đầu từ startY
        private void SpawnRange(int startIndex, int endIndex, float startY)
        {
            int claimedIndex = _save.RewardClaimed;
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

                float h = MeasureItemHeight(dataIndex, reward, rt);
                _itemHeights[dataIndex] = h;
                _itemPositions[dataIndex] = currentY;
                rt.anchoredPosition = new Vector2(0, currentY);

                _activeItems[dataIndex] = item;
                // dataIndex tăng dần → append lần lượt là đã đúng thứ tự vẽ, không cần re-sort.
                item.transform.SetAsLastSibling();
                currentY += h;
            }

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

            UpdateContentSizeEstimate();
        }

        // ─── Recycling ─────────────────────────────────────────────────────────

        /// <summary>
        /// Hàm này tự gọi lại chính nó qua 2 đường: SpawnSingle → ForceRebuildLayoutImmediate
        /// → ScrollRect kích onValueChanged, và self-heal → InitialLayout → fill. Vòng lồng
        /// đó sửa _minIndex/_maxIndex/_activeItems ngay dưới chân vòng while đang chạy, nên
        /// phải chặn re-entrancy.
        /// </summary>
        /// <param name="spawnBudget">Trần item spawn trong lần gọi này. Đường gọi mỗi frame
        /// (onValueChanged / tween OnUpdate) dùng default; đường dựng lại window một lần
        /// (InitialLayout, JumpToIndex, tween OnComplete) phải truyền UNLIMITED_SPAWN.</param>
        private void CheckItemRecycling(int spawnBudget = MAX_SPAWN_PER_FRAME)
        {
            if (IsLayouting || _inRecycleCheck) return;

            _inRecycleCheck = true;
            try
            {
                RecycleAndFill(spawnBudget);
            }
            finally
            {
                _inRecycleCheck = false;
            }
        }

        private void RecycleAndFill(int spawnBudget)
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
            while (spawnBudget > 0 && _maxIndex + 1 < total && _itemPositions[_maxIndex] + _itemHeights[_maxIndex] < viewportTopY + buffer)
            {
                float startY = _itemPositions[_maxIndex] + _itemHeights[_maxIndex];
                SpawnSingle(_maxIndex + 1, startY, false);
                _maxIndex++;
                spawnBudget--;
            }

            // ── Spawn thêm phía dưới nếu gần bottom viewport ─────────────────
            while (spawnBudget > 0 && _minIndex - 1 >= 0 && _itemPositions[_minIndex] > viewportBottomY - buffer)
            {
                int prev = _minIndex - 1;
                // Spawn tạm ở y=0 để lấy height thực
                float h = SpawnSingle(prev, 0f, true);
                float newY = _itemPositions[_minIndex] - h;
                spawnBudget--;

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
                _activeItems[prev].RectTransform.anchoredPosition = new Vector2(0, newY);
                _minIndex = prev;
            }

            UpdateContentSizeEstimate();
        }
        
        private void RebuildWindowFromScrollPosition()
        {
            float viewportBottomY = -_scrollView.content.anchoredPosition.y;
            int total = GetTotalRewardCount();
            int approxIndex = Mathf.Clamp(
                Mathf.FloorToInt(viewportBottomY / EstimatedItemHeight), 0, total - 1);

            if (_scrollTween != null && _scrollTween.IsActive())
            {
                RespawnWindowAt(approxIndex);
                return;
            }

            InitialLayout(approxIndex);
        }

        private void RespawnWindowAt(int focusDataIndex)
        {
            _layoutDepth++;
            try
            {
                int total = GetTotalRewardCount();
                focusDataIndex = Mathf.Clamp(focusDataIndex, 0, total - 1);

                foreach (var kvp in _activeItems)
                    ReturnItemToPool(kvp.Value);
                _activeItems.Clear();
                _itemHeights.Clear();
                _itemPositions.Clear();
                _targetProgress.Clear();
                _minIndex = 0;
                _maxIndex = -1;

                int windowSize = CalculateWindowSize();
                int winStart = Mathf.Max(0, focusDataIndex - windowSize / 2);
                int winEnd = Mathf.Min(total - 1, winStart + windowSize - 1);
                winStart = Mathf.Max(0, winEnd - windowSize + 1);

                SpawnRange(winStart, winEnd, winStart * EstimatedItemHeight);
            }
            finally
            {
                _layoutDepth--;
            }
        }

        /// Dịch toàn bộ item đang active (và content scroll) theo delta để bù sai lệch tích lũy từ ước tính height.
        /// Giữ nguyên vị trí hiển thị trên màn hình.
        private void ShiftActiveItems(float delta)
        {
            foreach (var kvp in _activeItems)
            {
                int idx = kvp.Key;
                _itemPositions[idx] += delta;
                var rt = kvp.Value.RectTransform;
                var pos = rt.anchoredPosition;
                pos.y += delta;
                rt.anchoredPosition = pos;
            }

            var contentPos = _scrollView.content.anchoredPosition;
            contentPos.y -= delta;
            _scrollView.content.anchoredPosition = contentPos;
        }

        /// Spawn đúng 1 item tại startY, trả về height thực.
        /// <paramref name="prepend"/> = item nằm dưới _minIndex (ngược lại: trên _maxIndex).
        private float SpawnSingle(int dataIndex, float startY, bool prepend)
        {
            if (_activeItems.ContainsKey(dataIndex))
                return _itemHeights.TryGetValue(dataIndex, out float known) ? known : 0f;

            int claimedIndex = _save.RewardClaimed;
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

            float h = MeasureItemHeight(dataIndex, reward, rt);
            _itemHeights[dataIndex] = h;
            _itemPositions[dataIndex] = startY;
            rt.anchoredPosition = new Vector2(0, startY);
            _activeItems[dataIndex] = item;

            // Spawn luôn xảy ra ở một trong hai đầu window, nên chỉ cần đẩy item mới ra
            // đầu/cuối là giữ được bất biến "active items xếp tăng dần theo sibling index"
            // (recycle cũng chỉ bỏ ở hai đầu). Không cần sort lại cả list.
            if (prepend) item.transform.SetAsFirstSibling();
            else item.transform.SetAsLastSibling();

            return h;
        }

        /// Height thực của item, 2 tầng cache: theo dataIndex (chính xác tuyệt đối) rồi theo loại
        /// item (JourneyItemHeightCache). Nhờ vậy ForceRebuildLayoutImmediate — phần đắt nhất của
        /// 1 lần spawn — chỉ chạy tối đa 1 lần cho mỗi loại. Layout vẫn được Unity rebuild batched
        /// cuối frame; ở đây chỉ cần con số height ngay lập tức để xếp vị trí.
        private float MeasureItemHeight(int dataIndex, RewardJourney reward, RectTransform rt)
        {
            if (_itemHeights.TryGetValue(dataIndex, out float cached) && cached > 0f)
                return cached;

            return _heightCache.Measure(reward, rt);
        }

        /// Content height = phần đã biết chính xác (tới mép trên của _maxIndex) + estimate cho
        /// phần chưa spawn. Càng cuộn lên càng chính xác, tới item cuối thì đúng tuyệt đối — nhờ
        /// vậy maxScroll (clamp ở ApplyScrollToCenterItem/GetTargetAnchoredPositionY) và scrollbar
        /// không còn lệch theo sai số tích lũy giữa estimate và height thực.
        ///
        /// Không cần lo elastic snap khi size đổi: item luôn được spawn tới quá viewportTop +
        /// buffer nên knownTop >= viewportTopY, kéo theo maxScroll mới >= scroll hiện tại.
        private void UpdateContentSizeEstimate()
        {
            if (!_itemPositions.TryGetValue(_maxIndex, out float topPos)) return;
            if (!_itemHeights.TryGetValue(_maxIndex, out float topHeight)) return;

            int total = GetTotalRewardCount();
            float knownTop = topPos + topHeight;
            float target = knownTop + (total - 1 - _maxIndex) * EstimatedItemHeight;

            var size = _scrollView.content.sizeDelta;
            if (Mathf.Abs(size.y - target) < 1f) return;

            size.y = target;
            _scrollView.content.sizeDelta = size;
        }

        // ─── Scroll ────────────────────────────────────────────────────────────

        private void ScrollToCurrent()
        {
            InitialLayout(CurrentLevelIndex);
        }

        private void ScrollToTop()
        {
            TweenToTarget(CurrentLevelIndex);
        }

        private void ScrollToBottom()
        {
            TweenToTarget(0);
        }

        private float GetTargetAnchoredPositionY(int dataIndex)
        {
            float itemBottomY = _itemPositions.TryGetValue(dataIndex, out float pos) ? pos : dataIndex * EstimatedItemHeight;
            float itemHeight = _itemHeights.TryGetValue(dataIndex, out float h) ? h : EstimatedItemHeight;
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

            if (_scrollTween != null && _scrollTween.IsActive())
            {
                _scrollTween.Kill();
            }
            _scrollTween = null;

            var originalMovementType = _scrollView.movementType;
            _scrollView.movementType = ScrollRect.MovementType.Clamped;

            float viewportHeight = _viewportHeight > 0f ? _viewportHeight : ViewportHeightNow();
            float targetY = GetTargetAnchoredPositionY(dataIndex);

            if (Mathf.Abs(_scrollView.content.anchoredPosition.y - targetY) > viewportHeight * MAX_TWEEN_DISTANCE_VIEWPORTS)
            {
                targetY = PrepareFarJump(dataIndex);
            }

            if (Mathf.Approximately(_scrollView.content.anchoredPosition.y, targetY))
            {
                _scrollView.movementType = originalMovementType;
                UpdateNavButtonsVisibility();
                return;
            }

            _scrollView.StopMovement();

            Tweener tween = null;
            tween = _scrollView.content.DOAnchorPosY(targetY, _tweenDuration)
                .SetEase(Ease.OutCubic)
                .OnUpdate(() =>
                {
                    CheckItemRecycling();

                    if (tween == null || !tween.IsActive()) return;

                    if (_activeItems.ContainsKey(dataIndex))
                    {
                        float exactTargetY = GetTargetAnchoredPositionY(dataIndex);
                        if (!Mathf.Approximately(targetY, exactTargetY))
                        {
                            targetY = exactTargetY;
                            tween.ChangeEndValue(new Vector2(_contentAnchoredX, targetY), false);
                        }
                    }
                })
                .OnComplete(() =>
                {
                    _scrollView.movementType = originalMovementType;
                    _scrollTween = null;
                    // Tween kết thúc là content dừng hẳn → không còn onValueChanged nào để fill
                    // tiếp phần bị MAX_SPAWN_PER_FRAME cắt trong lúc tween. Fill nốt tại đây.
                    CheckItemRecycling(UNLIMITED_SPAWN);
                    UpdateNavButtonsVisibility();
                })
                .OnKill(() =>
                {
                    _scrollView.movementType = originalMovementType;
                    UpdateNavButtonsVisibility();
                });

            _scrollTween = tween;
        }

        private float PrepareFarJump(int dataIndex)
        {
            float fromY = _scrollView.content.anchoredPosition.y;

            JumpToIndex(dataIndex);

            float landingY = GetTargetAnchoredPositionY(dataIndex);
            float contentHeight = _scrollView.content.rect.height;
            float minY = -Mathf.Max(0f, contentHeight - _viewportHeight);
            float approachY = Mathf.Clamp(landingY + Mathf.Sign(fromY - landingY) * _viewportHeight, minY, 0f);

            _scrollView.StopMovement();
            var pos = _scrollView.content.anchoredPosition;
            pos.y = approachY;
            _scrollView.content.anchoredPosition = pos;

            CheckItemRecycling(UNLIMITED_SPAWN);

            return GetTargetAnchoredPositionY(dataIndex);
        }

        /// Đang đứng ở item current level → ẩn cả 2 nút (không còn đích nào để nhảy tới).
        /// Ngoài ra nút bottom vẫn ẩn khi content đã ở đáy.
        private void UpdateNavButtonsVisibility()
        {
            if (_scrollView == null) return;

            float posY = _scrollView.content.anchoredPosition.y;
            bool atCurrentLevel = Mathf.Abs(posY - GetTargetAnchoredPositionY(CurrentLevelIndex)) <= NAV_SNAP_THRESHOLD;

            SetActive(_topButton, !atCurrentLevel);
            SetActive(_bottomButton, !atCurrentLevel && posY < -1f);
        }

        private static void SetActive(Button button, bool active)
        {
            if (button == null) return;

            var go = button.gameObject;
            if (go.activeSelf == active) return;

            go.SetActive(active);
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
                _heightCache.InvalidateIfWidthChanged(_scrollView.content.rect.width);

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

                float startY = winStart * EstimatedItemHeight;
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
            CheckItemRecycling(UNLIMITED_SPAWN);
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
            float itemHeight = _itemHeights.TryGetValue(dataIndex, out float h) ? h : EstimatedItemHeight;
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
            UpdateNavButtonsVisibility();
        }

        // ─── Helper ────────────────────────────────────────────────────────────

        private int GetTotalRewardCount()
        {
            if (_journeyController.RewardDataLoop != null && _journeyController.RewardDataLoop.rewards.Length > 0)
                return 10000;
            return _journeyController.RewardData.rewards.Length;
        }

        IEnumerator DoAnimation()
        {
            // finally: routine bị StopCoroutine (Show gọi lại) hoặc page tắt giữa chừng thì
            // iterator vẫn được Dispose → gate không kẹt block vĩnh viễn.
            SetInputBlocked(true);
            try
            {
                yield return null;
                ScrollToCurrent();
                yield return null;
                CheckItemRecycling(UNLIMITED_SPAWN);

                int userLevel = _userData.Level;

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
            }
            finally
            {
                SetInputBlocked(false);
            }

            yield return AutoClaimLevelRewards();
            _animationRoutine = null;
        }

        private void SetInputBlocked(bool blocked)
        {
            if (inputGate != null && inputGate is IPageInputGate gate)
                gate.SetBlocked(blocked);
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
                    _gamePopup?.Show<JourneyRewardChapterPopup>().SetUpReward(chapterIndex);
                }

                yield break;
            }

            if (!_journeyController.PendingLevelReward) yield break;

            var rewards = _journeyController.BuildLevelReward();
            _journeyController.OnClaimReward();

            if (rewards != null && rewards.Count > 0)
            {
                _rewardPresenter.ShowRewards("Journey Rewards!", 100, rewards.ToArray());
                _rewardGranter?.GrantAll(rewards, JourneyIds.Source, true);
            }
        }
    }
}
