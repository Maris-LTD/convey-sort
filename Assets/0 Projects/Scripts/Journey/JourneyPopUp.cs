using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Journey
{
    [PopupPath("UI/Popups/JourneyPopUp")]
    public class JourneyPopUp : PopupBase
    {
        [Header("Config")]
        [SerializeField] private JourneyItem _itemPrefab;

        [Header("Common")]
        [SerializeField] private ScrollRect _scrollView;
        [SerializeField] private Button _topButton;
        [SerializeField] private Button _bottomButton;

        [Inject] private readonly IJourneyController _journeyController;

        private const int POOL_SIZE = 15;                 // Số item được pool
        private const float BUFFER_MULTIPLIER = 0.5f;     // Buffer khi recycle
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

        // Guard: chặn CheckItemRecycling trong lúc đang reset/layout toàn bộ,
        // tránh trường hợp content.anchoredPosition còn cũ (lệch xa) khiến
        // toàn bộ item vừa spawn bị hiểu nhầm là ngoài viewport và bị recycle hết.
        private bool _isLayouting;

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

            BuildPool();
        }

        public override void Refresh()
        {
            base.Refresh();
            ScrollToCurrent();
        }

        /// Tìm dataIndex của item tương ứng với level hiện tại của user.
        /// Trả về item đầu tiên có displayLevel >= userLevel.
        private int FindCurrentLevelDataIndex()
        {
            int userLevel = UserData.Data.level;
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

        private void BuildPool()
        {
            for (int i = 0; i < POOL_SIZE; i++)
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
            _isLayouting = true;
            try
            {
                int total = GetTotalRewardCount();
                focusDataIndex = Mathf.Clamp(focusDataIndex, 0, total - 1);

                // Trả hết item về pool
                foreach (var kvp in _activeItems)
                    ReturnItemToPool(kvp.Value);
                _activeItems.Clear();
                _itemHeights.Clear();
                _itemPositions.Clear();
                _minIndex = 0;
                _maxIndex = -1;

                // Content size estimate (để scrollbar đúng) — sẽ tinh chỉnh khi cuộn
                _scrollView.content.sizeDelta = new Vector2(_scrollView.content.sizeDelta.x, total * AVG_ITEM_HEIGHT);

                // Spawn window nhỏ quanh focusDataIndex
                int windowSize = POOL_SIZE - 5;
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
                _isLayouting = false;
            }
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
                item.SetUp(reward, dataIndex, isClaim);

                // Rebuild để ContentSizeFitter ra height thực
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

                float h = rt.rect.height;
                _itemHeights[dataIndex] = h;
                _itemPositions[dataIndex] = currentY;
                rt.anchoredPosition = new Vector2(0, currentY);

                _activeItems[dataIndex] = item;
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
        }

        // ─── Recycling ─────────────────────────────────────────────────────────

        private void CheckItemRecycling()
        {
            if (_isLayouting || _activeItems.Count == 0) return;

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
                // Đặt sát dưới _minIndex hiện tại
                float newY = _itemPositions[_minIndex] - h;
                _itemPositions[prev] = newY;
                _activeItems[prev].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, newY);
                _minIndex = prev;
            }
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
            item.SetUp(reward, dataIndex, isClaim);

            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

            float h = rt.rect.height;
            _itemHeights[dataIndex] = h;
            _itemPositions[dataIndex] = startY;
            rt.anchoredPosition = new Vector2(0, startY);
            _activeItems[dataIndex] = item;

            return h;
        }

        // ─── Scroll ────────────────────────────────────────────────────────────

        private void ScrollToCurrent()
        {
            InitialLayout(FindCurrentLevelDataIndex());
        }

        private void ScrollToTop()
        {
            ScrollToCurrent();
        }

        private void ScrollToBottom()
        {
            JumpToIndex(0);
        }

        /// Jump đến một vị trí xa — reset pool và spawn lại window quanh dataIndex
        private void JumpToIndex(int dataIndex)
        {
            int total = GetTotalRewardCount();
            dataIndex = Mathf.Clamp(dataIndex, 0, total - 1);

            // Trả hết item về pool
            foreach (var kvp in _activeItems)
                ReturnItemToPool(kvp.Value);
            _activeItems.Clear();
            _itemHeights.Clear();
            _itemPositions.Clear();
            _minIndex = 0;
            _maxIndex = -1;

            // Spawn window quanh dataIndex
            int windowSize = POOL_SIZE - 5;
            int winStart = Mathf.Max(0, dataIndex - windowSize / 2);
            int winEnd = Mathf.Min(total - 1, winStart + windowSize - 1);
            winStart = Mathf.Max(0, winEnd - windowSize + 1);

            float startY = winStart * AVG_ITEM_HEIGHT;
            SpawnRange(winStart, winEnd, startY);

            // Scroll đến item — căn giữa viewport
            if (_itemPositions.ContainsKey(dataIndex))
                ApplyScrollToCenterItem(dataIndex);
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
            _scrollView.velocity = Vector2.zero;  // triệt tiêu quán tính kéo còn sót
            var pos = _scrollView.content.anchoredPosition;
            pos.y = -targetScrollY;
            _scrollView.content.anchoredPosition = pos;
        }

        public void OnValueChanged(Vector2 value)
        {
            CheckItemRecycling();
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
            yield return null;
        }
        
        private void ClaimReward()
        {
            
        }
    }
}
