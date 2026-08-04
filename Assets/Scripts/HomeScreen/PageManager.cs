using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MNV
{
    public class PageManager : Singleton<PageManager>
    {
        [System.Serializable]
        public class PageData
        {
            public PageType pageType;
            public SlidePage page;
        }

        [SerializeField]
        private List<PageData> pages;

        [SerializeField]
        private BottomTabVisual[] tabVisuals;

        private Dictionary<PageType, SlidePage> pageDict;
        private Dictionary<PageType, int> pageIndexes;

        private PageType currentType;
        private SlidePage currentPage;

        private float with;

        public float Width =>
            with > 0 ? with : with = ((RectTransform)transform).rect.width;

        protected override void Awake()
        {
            base.Awake();
            pageDict = new Dictionary<PageType, SlidePage>();
            pageIndexes = new Dictionary<PageType, int>();

            for (int i = 0; i < pages.Count; i++)
            {
                pageDict.Add(pages[i].pageType, pages[i].page);
                pageIndexes.Add(pages[i].pageType, i);

                pages[i].page.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            currentPage = pageDict[PageType.Home];
            currentType = PageType.Home;

            currentPage.gameObject.SetActive(true);

            tabVisuals[pageIndexes[PageType.Home]].SetSelected(true, 0);
        }

        public SlidePage CurrentPage => currentPage;

        public bool TryGetNeighbor(int direction, out SlidePage page, out PageType type)
        {
            page = null;
            type = currentType;

            if (!pageIndexes.TryGetValue(currentType, out int currentIndex))
                return false;

            int targetIndex = currentIndex + direction;

            if (targetIndex < 0 || targetIndex >= pages.Count)
                return false;

            page = pages[targetIndex].page;
            type = pages[targetIndex].pageType;

            return page != null;
        }

        public void ApplySwipeResult(PageType targetType)
        {
            if (targetType == currentType ||
                !pageDict.TryGetValue(targetType, out SlidePage page))
                return;

            tabVisuals[pageIndexes[currentType]].SetSelected(false);
            tabVisuals[pageIndexes[targetType]].SetSelected(true);

            currentType = targetType;
            currentPage = page;
        }

        public void Open(PageType targetType)
        {
            SlidePage nextPage = pageDict[targetType];

            if (currentPage == nextPage)
                return;

            bool moveRight = true;

            if (currentPage != null)
            {
                int currentIndex = pageIndexes[currentType];
                int targetIndex = pageIndexes[targetType];

                moveRight = targetIndex > currentIndex;

                currentPage.Hide(moveRight);

                tabVisuals[currentIndex].SetSelected(false);
            }

            nextPage.Show(moveRight);

            int nextIndex = pageIndexes[targetType];

            tabVisuals[nextIndex].SetSelected(true);

            currentPage = nextPage;
            currentType = targetType;
        }
    }

    public enum PageType
    {
        Home,
        Shop,
        Leaderboard,
        Journey,
        SomethingIdkReplaceLater
    }
}