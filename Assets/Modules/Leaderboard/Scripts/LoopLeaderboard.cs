using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard
{
    public partial class LoopLeaderboard : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private LeaderboardItem itemPrefab;

        [Header("My Rank")]
        [SerializeField] private LeaderboardItem myRankTop;
        [SerializeField] private LeaderboardItem myRankBottom;

        [Header("Debug")]
        [SerializeField] private bool useFakeDataOnStart;

        [Header("Settings")]
        [SerializeField] private float bottomOffset = 0f;
        [SerializeField] private float spacing = 0f;

        [Inject] private readonly IAvatarProvider avatars;

        private readonly List<LeaderboardItem> visibleItems = new();
        private List<LeaderboardData> datas;
        private float itemHeight;
        private int poolSize;
        private int myRankIndex = -1;
        private bool initialized;
        private LeaderboardData myData;
        private Tweener scrollTween;

        public int MyRank => myData?.Rank ?? -1;
        public LeaderboardItem MyRankTop => myRankTop;
        public LeaderboardItem MyRankBottom => myRankBottom;

        private void Awake()
        {
            SetupFloatingRowClick(myRankTop);
            SetupFloatingRowClick(myRankBottom);
        }

        private void Start()
        {
            if (useFakeDataOnStart)
                DataProcess(LeaderboardTestData.GenerateFakeData(avatars));
        }

        public void SetData(List<LeaderboardEntry> entries)
        {
            scrollTween?.Kill();
            DataProcess(LeaderboardEntryMapper.ToDataList(entries, avatars));
        }

        private void OnDestroy()
        {
            scrollTween?.Kill();
            if (scrollRect != null)
                scrollRect.onValueChanged.RemoveListener(OnScroll);
            TeardownFloatingRowClick(myRankTop);
            TeardownFloatingRowClick(myRankBottom);
        }

        private void SetupFloatingRowClick(LeaderboardItem item)
        {
            if (item == null) return;
            var btn = item.GetComponent<Button>() ?? item.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            var graphic = item.GetComponent<Graphic>() ?? item.GetComponentInChildren<Graphic>();
            if (graphic != null) btn.targetGraphic = graphic;
            btn.onClick.RemoveListener(OnFloatingRowClicked);
            btn.onClick.AddListener(OnFloatingRowClicked);
        }

        private void TeardownFloatingRowClick(LeaderboardItem item)
        {
            if (item == null) return;
            var btn = item.GetComponent<Button>();
            if (btn != null) btn.onClick.RemoveListener(OnFloatingRowClicked);
        }

        public void OnFloatingRowClicked() => ScrollToMyRank(true);

        private void DataProcess(List<LeaderboardData> leaderboardDatas)
        {
            leaderboardDatas.Sort((a, b) => a.Rank.CompareTo(b.Rank));
            myData = leaderboardDatas.Find(d => d.IsMe);
            Init(leaderboardDatas);
        }

        public void Init(List<LeaderboardData> leaderboardDatas)
        {
            datas = leaderboardDatas;
            FindMyRank();

            if (!initialized)
            {
                var itemRect = ((RectTransform)itemPrefab.transform).rect;
                itemHeight = (itemRect.height > 0 ? itemRect.height : ((RectTransform)itemPrefab.transform).sizeDelta.y) + spacing;
                var vpRect = scrollRect.viewport != null ? scrollRect.viewport.rect : Rect.zero;
                float viewportHeight = vpRect.height > 0 ? vpRect.height : (scrollRect.viewport != null ? scrollRect.viewport.sizeDelta.y : 0);
                poolSize = Mathf.Min(Mathf.CeilToInt(viewportHeight / itemHeight) + 4, datas.Count);
                CreatePool();
                scrollRect.onValueChanged.AddListener(OnScroll);
                initialized = true;
            }

            if (scrollRect != null && scrollRect.content != null)
                scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, datas.Count * itemHeight + bottomOffset);

            for (int i = 0; i < visibleItems.Count; i++)
                visibleItems[i].DataIndex = -1;

            RefreshVisibleItems();
        }

        private void CreatePool()
        {
            itemPrefab.gameObject.SetActive(false);
            for (int i = 0; i < poolSize; i++)
            {
                LeaderboardItem item = Instantiate(itemPrefab, scrollRect.content);
                item.gameObject.SetActive(true);
                item.DataIndex = -1;
                visibleItems.Add(item);
            }
        }

        private void FindMyRank()
        {
            myRankIndex = -1;
            myData = datas?.Find(d => d.IsMe);
            if (myData == null) return;
            if (myRankTop != null) myRankTop.Setup(myData);
            if (myRankBottom != null) myRankBottom.Setup(myData);

            for (int i = 0; i < datas.Count; i++)
            {
                if (datas[i].IsMe) { myRankIndex = i; break; }
            }
        }

        private void OnScroll(Vector2 value) => RefreshVisibleItems();

        private void RefreshVisibleItems()
        {
            if (datas == null || datas.Count == 0 || scrollRect == null || scrollRect.content == null) return;

            float scrollY = Mathf.Max(0, scrollRect.content.anchoredPosition.y);
            int firstVisibleIndex = Mathf.Max(0, Mathf.FloorToInt(scrollY / itemHeight));

            for (int i = 0; i < visibleItems.Count; i++)
            {
                int dataIndex = firstVisibleIndex + i;
                LeaderboardItem item = visibleItems[i];
                if (dataIndex >= datas.Count) { item.gameObject.SetActive(false); continue; }

                item.gameObject.SetActive(true);
                ((RectTransform)item.transform).anchoredPosition = new Vector2(0, -dataIndex * itemHeight);
                if (item.DataIndex != dataIndex)
                {
                    item.DataIndex = dataIndex;
                    item.Setup(datas[dataIndex]);
                }
            }
            UpdateMyRankIndicator();
        }

        private void UpdateMyRankIndicator()
        {
            if (myData == null || myRankIndex < 0 || scrollRect == null || scrollRect.viewport == null)
            {
                if (myRankTop != null) myRankTop.gameObject.SetActive(false);
                if (myRankBottom != null) myRankBottom.gameObject.SetActive(false);
                return;
            }

            float scrollY = scrollRect.content.anchoredPosition.y;
            var vpRect = scrollRect.viewport.rect;
            float viewportHeight = vpRect.height > 0 ? vpRect.height : scrollRect.viewport.sizeDelta.y;
            float myTop = myRankIndex * itemHeight;
            float myBottom = myTop + itemHeight;

            bool isVisible = myBottom > scrollY && myTop < scrollY + viewportHeight;
            if (isVisible)
            {
                if (myRankTop != null) myRankTop.gameObject.SetActive(false);
                if (myRankBottom != null) myRankBottom.gameObject.SetActive(false);
                return;
            }

            bool above = myBottom <= scrollY;
            if (myRankTop != null) myRankTop.gameObject.SetActive(above);
            if (myRankBottom != null) myRankBottom.gameObject.SetActive(!above);
        }

        public void ScrollToTop()
        {
            scrollTween?.Kill();
            if (scrollRect != null && scrollRect.content != null)
            {
                scrollRect.StopMovement();
                scrollRect.content.anchoredPosition = Vector2.zero;
                RefreshVisibleItems();
            }
        }

        public void ScrollToMyRank(bool animated = false, float duration = 0.35f)
        {
            if (myRankIndex < 0 || scrollRect == null || scrollRect.viewport == null || scrollRect.content == null) return;
            scrollTween?.Kill();
            scrollRect.StopMovement();
            var vpRect = scrollRect.viewport.rect;
            float viewportHeight = vpRect.height > 0 ? vpRect.height : scrollRect.viewport.sizeDelta.y;
            float targetY = myRankIndex * itemHeight - viewportHeight * 0.5f + itemHeight * 0.5f;
            float contentHeight = scrollRect.content.rect.height > 0 ? scrollRect.content.rect.height : scrollRect.content.sizeDelta.y;
            float maxY = Mathf.Max(0, contentHeight - viewportHeight);
            targetY = Mathf.Clamp(targetY, 0, maxY);

            if (!animated || duration <= 0f)
            {
                scrollRect.content.anchoredPosition = new Vector2(scrollRect.content.anchoredPosition.x, targetY);
                RefreshVisibleItems();
                return;
            }

            scrollTween = DOTween.To(
                () => scrollRect.content.anchoredPosition.y,
                y =>
                {
                    if (scrollRect != null && scrollRect.content != null)
                    {
                        scrollRect.content.anchoredPosition = new Vector2(scrollRect.content.anchoredPosition.x, y);
                        RefreshVisibleItems();
                    }
                },
                targetY,
                duration)
                .SetEase(Ease.OutCubic);
        }
    }
}
