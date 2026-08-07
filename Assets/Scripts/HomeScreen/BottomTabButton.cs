using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class BottomTabButton : MonoBehaviour
    {
        [SerializeField]
        private PageType pageType;

        Button btn;

        void Awake()
        {
            btn = GetComponent<Button>();

            btn.onClick.AddListener(OnClick);
        }

        void OnClick()
        {
            var elementId = pageType switch
            {
                PageType.Shop => VCGames.LiveOps.Analytics.Game.ElementId.BtnShop,
                PageType.Leaderboard => VCGames.LiveOps.Analytics.Game.ElementId.BtnLeaderboard,
                _ => null,
            };
            if (elementId != null)
                BallSort.Analytics.GameScreenAnalytics.Click(elementId);

            PageManager.Instance.Open(pageType);
        }
    }
}