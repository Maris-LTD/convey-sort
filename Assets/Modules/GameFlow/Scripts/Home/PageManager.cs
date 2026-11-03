using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Singletons;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class PageManager : MonoSingleton<PageManager>
    {
        [System.Serializable]
        public class PageData
        {
            public string pageId;
            public SlidePage page;
        }

        [SerializeField]
        private List<PageData> pages;

        [SerializeField]
        private BottomTabVisual[] tabVisuals;

        [Inject] private readonly IModuleUiRegistry _moduleUi;

        private Dictionary<string, SlidePage> pageDict;
        private Dictionary<string, int> pageIndexes;

        private string currentId;
        private SlidePage currentPage;
        private PageSwipeDrag swipeDrag;

        private float with;

        public float Width =>
            with > 0 ? with : with = ((RectTransform)transform).rect.width;

        protected override void Awake()
        {
            base.Awake();
            pageDict = new Dictionary<string, SlidePage>(StringComparer.OrdinalIgnoreCase);
            pageIndexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < pages.Count; i++)
            {
                pageIndexes.Add(pages[i].pageId, i);

                if (pages[i].page != null)
                    Adopt(pages[i].pageId, pages[i].page);
            }

            if (_moduleUi == null)
                return;

            _moduleUi.PageRegistered += Adopt;
            for (int i = 0; i < pages.Count; i++)
            {
                SlidePage modulePage = _moduleUi.FindPage(pages[i].pageId);
                if (modulePage != null)
                    Adopt(pages[i].pageId, modulePage);
            }

            ApplyTabGate();
        }

        private void ApplyTabGate()
        {
            for (int i = 0; i < pages.Count && i < (tabVisuals?.Length ?? 0); i++)
                if (!HomeTabsGate.IsTabEnabled(pages[i].pageId) && tabVisuals[i] != null)
                    tabVisuals[i].gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_moduleUi != null)
                _moduleUi.PageRegistered -= Adopt;
        }

        private void Adopt(string pageId, SlidePage page)
        {
            if (page == null || !pageIndexes.ContainsKey(pageId))
                return;

            pageDict[pageId] = page;

            if (page != currentPage)
                page.gameObject.SetActive(false);
        }

        private void Start()
        {
            currentPage = pageDict[PageIds.Home];
            currentId = PageIds.Home;

            currentPage.ShowImmediate();

            SetTabSelected(pageIndexes[PageIds.Home], true, 0f);
        }

        public SlidePage CurrentPage => currentPage;

        public void RegisterSwipeDrag(PageSwipeDrag drag)
        {
            swipeDrag = drag;
        }

        private void SetTabSelected(int index, bool selected, float tweenTime = 0.2f)
        {
            if (tabVisuals == null || index < 0 || index >= tabVisuals.Length ||
                !HomeTabsGate.IsTabEnabled(pages[index].pageId))
                return;

            if (tabVisuals[index] != null)
                tabVisuals[index].SetSelected(selected, tweenTime);
        }

        public bool TryGetNeighbor(int direction, out SlidePage page, out string pageId)
        {
            page = null;
            pageId = currentId;

            if (!pageIndexes.TryGetValue(currentId, out int currentIndex))
                return false;

            for (int targetIndex = currentIndex + direction;
                 targetIndex >= 0 && targetIndex < pages.Count;
                 targetIndex += direction)
            {
                if (!HomeTabsGate.IsTabEnabled(pages[targetIndex].pageId))
                    continue;

                if (!pageDict.TryGetValue(pages[targetIndex].pageId, out page) || page == null)
                    continue;

                pageId = pages[targetIndex].pageId;
                return true;
            }

            page = null;
            return false;
        }

        public void ApplySwipeResult(string targetId)
        {
            if (string.Equals(targetId, currentId, StringComparison.OrdinalIgnoreCase) ||
                !pageDict.TryGetValue(targetId, out SlidePage page))
                return;

            SetTabSelected(pageIndexes[currentId], false);
            SetTabSelected(pageIndexes[targetId], true);

            currentId = pages[pageIndexes[targetId]].pageId;
            currentPage = page;

            TrackPageOpened(currentId);
        }

        // Vuốt và bấm tab là CÙNG một hành vi "mở page" với người chơi, nên phải sinh cùng bộ log —
        // để hai đường tự log riêng là cách phễu lệch im lặng (vuốt sang Journey không tính join).
        private static void TrackPageOpened(string pageId)
        {
            Eject.GetService<IUiAnalytics>()?.ScreenBase(pageId);
            GameEventBus.Publish(new PageOpenedEvent { PageId = pageId });
        }

        // Quay lại out-game (từ in-game) phải về đúng Home, không giữ page cũ:
        // reset tức thời, không tween, vì lúc này out-game vừa được bật lại.
        public void ResetToHome()
        {
            if (pageDict == null || !pageDict.TryGetValue(PageIds.Home, out SlidePage homePage))
                return;

            if (swipeDrag != null)
                swipeDrag.ForceStop();

            for (int i = 0; i < pages.Count; i++)
            {
                if (!pageDict.TryGetValue(pages[i].pageId, out SlidePage page) || page == null || page == homePage)
                    continue;

                page.HideImmediate();
                page.ResetToCenter();

                SetTabSelected(i, false, 0f);
            }

            homePage.ResetToCenter();
            homePage.ShowImmediate();

            currentPage = homePage;
            currentId = PageIds.Home;

            SetTabSelected(pageIndexes[PageIds.Home], true, 0f);
        }

        // force = điều hướng do hệ thống tự gọi (fly reward kéo về Home, sequence nội bộ),
        // luôn đi qua gate. Mọi đường do user bấm phải để force = false.
        public bool Open(string targetId, bool force = false)
        {
            if (!HomeTabsGate.IsTabEnabled(targetId))
                return false;

            if (string.IsNullOrEmpty(targetId) || !pageDict.TryGetValue(targetId, out SlidePage nextPage) || nextPage == null)
                return false;

            // Gate đang chặn (anim Play/entry sequence/coin fly): bấm tab mà vẫn đổi page sẽ tắt
            // HomePage → Unity huỷ EntrySequence giữa chừng → mất reward + kẹt overlay tap guard.
            if (!force && PageSwipeGate.IsBlocked)
                return true;

            // Bấm tab có thể xảy ra giữa lúc đang drag hoặc đang snap (ngón thứ 2, hoặc tap ngay sau khi thả).
            // Phải cắt drag trước, nếu không Commit() sẽ ghi đè kết quả Open và để 2 page cùng active.
            if (swipeDrag != null)
                swipeDrag.ForceStop();

            if (currentPage == nextPage)
                return true;

            string canonicalId = pages[pageIndexes[targetId]].pageId;
            TrackPageOpened(canonicalId);

            bool moveRight = true;

            if (currentPage != null)
            {
                int currentIndex = pageIndexes[currentId];
                int targetIndex = pageIndexes[canonicalId];

                moveRight = targetIndex > currentIndex;

                currentPage.Hide(moveRight);

                SetTabSelected(currentIndex, false);
            }

            nextPage.Show(moveRight);

            SetTabSelected(pageIndexes[canonicalId], true);

            currentPage = nextPage;
            currentId = canonicalId;
            return true;
        }
    }
}
