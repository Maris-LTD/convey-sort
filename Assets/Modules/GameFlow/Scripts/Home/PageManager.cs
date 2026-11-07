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
            public int pageType = -1;
            public SlidePage page;

            public string ResolvedPageId => !string.IsNullOrEmpty(pageId)
                ? pageId
                : pageType switch
                {
                    0 => PageIds.Home,
                    1 => PageIds.Leaderboard,
                    2 => PageIds.Settings,
                    _ => string.Empty,
                };
        }

        [SerializeField] private List<PageData> pages;
        [SerializeField] private BottomTabVisual[] tabVisuals;
        [Inject] private readonly IModuleUiRegistry _moduleUi;

        private Dictionary<string, SlidePage> pageDict;
        private Dictionary<string, int> pageIndexes;
        private string currentId;
        private SlidePage currentPage;
        private PageSwipeDrag swipeDrag;
        private float with;

        public float Width => with > 0 ? with : with = ((RectTransform)transform).rect.width;

        protected override void Awake()
        {
            base.Awake();
            pageDict = new Dictionary<string, SlidePage>(StringComparer.OrdinalIgnoreCase);
            pageIndexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < pages.Count; i++)
            {
                string id = pages[i].ResolvedPageId;
                if (string.IsNullOrEmpty(id)) continue;
                pages[i].pageId = id;
                pageIndexes[id] = i;
                if (pages[i].page != null) Adopt(id, pages[i].page);
            }

            if (_moduleUi == null) return;
            _moduleUi.PageRegistered += Adopt;
            for (int i = 0; i < pages.Count; i++)
            {
                SlidePage modulePage = _moduleUi.FindPage(pages[i].ResolvedPageId);
                if (modulePage != null) Adopt(pages[i].ResolvedPageId, modulePage);
            }
            ApplyTabGate();
        }

        private void ApplyTabGate()
        {
            for (int i = 0; i < pages.Count && i < (tabVisuals?.Length ?? 0); i++)
                if (!HomeTabsGate.IsTabEnabled(pages[i].ResolvedPageId) && tabVisuals[i] != null)
                    tabVisuals[i].gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_moduleUi != null) _moduleUi.PageRegistered -= Adopt;
        }

        private void Adopt(string pageId, SlidePage page)
        {
            if (page == null || !pageIndexes.ContainsKey(pageId)) return;
            pageDict[pageId] = page;
            if (page != currentPage && !page.IsActivating) page.gameObject.SetActive(false);
        }

        private void Start()
        {
            currentPage = pageDict[PageIds.Home];
            currentId = PageIds.Home;
            currentPage.ShowImmediate();
            SetTabSelected(pageIndexes[PageIds.Home], true, 0f);
        }

        public SlidePage CurrentPage => currentPage;
        public void RegisterSwipeDrag(PageSwipeDrag drag) => swipeDrag = drag;

        private void SetTabSelected(int index, bool selected, float tweenTime = 0.2f)
        {
            if (tabVisuals == null || index < 0 || index >= tabVisuals.Length ||
                !HomeTabsGate.IsTabEnabled(pages[index].ResolvedPageId)) return;
            if (tabVisuals[index] != null) tabVisuals[index].SetSelected(selected, tweenTime);
        }

        public bool TryGetNeighbor(int direction, out SlidePage page, out string pageId)
        {
            page = null;
            pageId = currentId;
            if (!pageIndexes.TryGetValue(currentId, out int currentIndex)) return false;

            for (int targetIndex = currentIndex + direction;
                 targetIndex >= 0 && targetIndex < pages.Count;
                 targetIndex += direction)
            {
                string id = pages[targetIndex].ResolvedPageId;
                if (!HomeTabsGate.IsTabEnabled(id)) continue;
                if (!pageDict.TryGetValue(id, out page) || page == null) continue;
                pageId = id;
                return true;
            }
            page = null;
            return false;
        }

        public void ApplySwipeResult(string targetId)
        {
            if (string.Equals(targetId, currentId, StringComparison.OrdinalIgnoreCase) ||
                !pageDict.TryGetValue(targetId, out SlidePage page)) return;

            SetTabSelected(pageIndexes[currentId], false);
            SetTabSelected(pageIndexes[targetId], true);
            currentId = pages[pageIndexes[targetId]].ResolvedPageId;
            currentPage = page;
            TrackPageOpened(currentId);
        }

        private static void TrackPageOpened(string pageId)
        {
            Eject.GetService<IUiAnalytics>()?.ScreenBase(pageId);
            GameEventBus.Publish(new PageOpenedEvent { PageId = pageId });
        }

        public void ResetToHome()
        {
            if (pageDict == null || !pageDict.TryGetValue(PageIds.Home, out SlidePage homePage)) return;
            if (swipeDrag != null) swipeDrag.ForceStop();

            for (int i = 0; i < pages.Count; i++)
            {
                string id = pages[i].ResolvedPageId;
                if (!pageDict.TryGetValue(id, out SlidePage page) || page == null || page == homePage) continue;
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

        public bool Open(string targetId, bool force = false)
        {
            if (!HomeTabsGate.IsTabEnabled(targetId)) return false;
            if (string.IsNullOrEmpty(targetId) || !pageDict.TryGetValue(targetId, out SlidePage nextPage) || nextPage == null)
                return false;
            if (!force && PageSwipeGate.IsBlocked) return true;
            if (swipeDrag != null) swipeDrag.ForceStop();
            if (currentPage == nextPage) return true;

            string canonicalId = pages[pageIndexes[targetId]].ResolvedPageId;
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
