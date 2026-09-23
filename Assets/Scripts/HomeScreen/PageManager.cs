using System.Collections.Generic;
using Games.Core.Singletons;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.Rendering;

namespace MNV
{
    public class PageManager : MonoSingleton<PageManager>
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
        private PageSwipeDrag swipeDrag;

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

            currentPage.ShowImmediate();

            SetTabSelected(pageIndexes[PageType.Home], true, 0f);
        }

        public SlidePage CurrentPage => currentPage;

        public void RegisterSwipeDrag(PageSwipeDrag drag)
        {
            swipeDrag = drag;
        }

        private void SetTabSelected(int index, bool selected, float tweenTime = 0.2f)
        {
            if (tabVisuals == null || index < 0 || index >= tabVisuals.Length)
                return;

            if (tabVisuals[index] != null)
                tabVisuals[index].SetSelected(selected, tweenTime);
        }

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

            SetTabSelected(pageIndexes[currentType], false);
            SetTabSelected(pageIndexes[targetType], true);

            currentType = targetType;
            currentPage = page;

            TrackPageOpened(targetType);
        }

        // Vuốt và bấm tab là CÙNG một hành vi "mở page" với người chơi, nên phải sinh cùng bộ log —
        // để hai đường tự log riêng là cách phễu lệch im lặng (vuốt sang Journey không tính join).
        private static void TrackPageOpened(PageType targetType)
        {
            BallSort.Analytics.GameScreenAnalytics.ScreenBase(targetType.ToString());

            if (targetType == PageType.Journey)
                BallSort.Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.Journey, oncePerSession: true);

            // Leaderboard tuần CHÍNH LÀ event weekly_reward. Cùng lý do chặn trùng như journey:
            // đây là màn mở đi mở lại trong một session, join chỉ có nghĩa "lượt tham gia đầu tiên".
            if (targetType == PageType.Leaderboard)
                BallSort.Analytics.GameFunnelAnalytics.EventJoin(
                    VCGames.LiveOps.Analytics.Game.LiveopsEventId.WeeklyReward, oncePerSession: true);
        }

        // Quay lại out-game (từ in-game) phải về đúng Home, không giữ page cũ:
        // reset tức thời, không tween, vì lúc này out-game vừa được bật lại.
        public void ResetToHome()
        {
            if (pageDict == null || !pageDict.TryGetValue(PageType.Home, out SlidePage homePage))
                return;

            if (swipeDrag != null)
                swipeDrag.ForceStop();

            for (int i = 0; i < pages.Count; i++)
            {
                SlidePage page = pages[i].page;

                if (page == null || page == homePage)
                    continue;

                page.HideImmediate();
                page.ResetToCenter();

                SetTabSelected(i, false, 0f);
            }

            homePage.ResetToCenter();
            homePage.ShowImmediate();

            currentPage = homePage;
            currentType = PageType.Home;

            SetTabSelected(pageIndexes[PageType.Home], true, 0f);
        }

        // force = điều hướng do hệ thống tự gọi (fly reward kéo về Home, sequence nội bộ),
        // luôn đi qua gate. Mọi đường do user bấm phải để force = false.
        public void Open(PageType targetType, bool force = false)
        {
            // Gate đang chặn (anim Play/entry sequence/coin fly): bấm tab mà vẫn đổi page sẽ tắt
            // HomePage → Unity huỷ EntrySequence giữa chừng → mất reward + kẹt overlay tap guard.
            if (!force && PageSwipeGate.IsBlocked)
                return;

            // Bấm tab có thể xảy ra giữa lúc đang drag hoặc đang snap (ngón thứ 2, hoặc tap ngay sau khi thả).
            // Phải cắt drag trước, nếu không Commit() sẽ ghi đè kết quả Open và để 2 page cùng active.
            if (swipeDrag != null)
                swipeDrag.ForceStop();

            if (!pageDict.TryGetValue(targetType, out SlidePage nextPage) || currentPage == nextPage)
                return;

            TrackPageOpened(targetType);

            bool moveRight = true;

            if (currentPage != null)
            {
                int currentIndex = pageIndexes[currentType];
                int targetIndex = pageIndexes[targetType];

                moveRight = targetIndex > currentIndex;

                currentPage.Hide(moveRight);

                SetTabSelected(currentIndex, false);
            }

            nextPage.Show(moveRight);

            SetTabSelected(pageIndexes[targetType], true);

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