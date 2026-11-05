using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class BottomTabButton : MonoBehaviour
    {
        [SerializeField]
        private string pageId;

        [SerializeField]
        private int pageType = -1;

        private Button btn;

        public string PageId
        {
            get => ResolvePageId();
            set => pageId = value;
        }

        public string ResolvePageId()
        {
            if (!string.IsNullOrEmpty(pageId))
                return pageId;

            return pageType switch
            {
                0 => PageIds.Home,
                1 => PageIds.Leaderboard,
                2 => PageIds.Settings,
                _ => string.Empty,
            };
        }

        private void Awake()
        {
            btn = GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            string targetPage = ResolvePageId();
            if (string.IsNullOrEmpty(targetPage))
                return;

            var elementId = targetPage switch
            {
                PageIds.Shop => GameFlowAnalytics.BtnShop,
                PageIds.Leaderboard => GameFlowAnalytics.BtnLeaderboard,
                _ => null,
            };
            if (elementId != null)
                GameFlowAnalytics.Click(elementId);

            PageManager.Instance.Open(targetPage, force: true);
        }
    }
}
