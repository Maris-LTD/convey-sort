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

            // Chốt màn nền ngay từ đầu. Thiếu bước này thì popup nào mở trước lần Open() đầu tiên
            // (vd LoadingPopup lúc boot) khi đóng sẽ không biết quay về đâu -> _lastScreen kẹt lại
            // popup đã tắt và mọi ui_click sau đó bị gán sai màn.
            BallSort.Analytics.GameScreenAnalytics.ScreenBase(
                VCGames.LiveOps.Analytics.Game.ScreenName.Home);
        }

        public void Open(PageType targetType)
        {
            SlidePage nextPage = pageDict[targetType];

            if (currentPage == nextPage)
                return;

            BallSort.Analytics.GameScreenAnalytics.ScreenBase(targetType.ToString());

            if (targetType == PageType.Journey)
                BallSort.Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.Journey, oncePerSession: true);

            // Leaderboard tuần CHÍNH LÀ event weekly_reward. Cùng lý do chặn trùng như journey:
            // đây là màn mở đi mở lại trong một session, join chỉ có nghĩa "lượt tham gia đầu tiên".
            if (targetType == PageType.Leaderboard)
                BallSort.Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.WeeklyReward, oncePerSession: true);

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