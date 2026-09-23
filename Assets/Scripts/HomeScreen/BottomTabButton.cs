using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class BottomTabButton : MonoBehaviour
    {
        [SerializeField]
        private string pageId;

        Button btn;

        void Awake()
        {
            btn = GetComponent<Button>();

            btn.onClick.AddListener(OnClick);
        }

        void OnClick()
        {
            var elementId = pageId switch
            {
                PageIds.Shop => VCGames.LiveOps.Analytics.Game.ElementId.BtnShop,
                PageIds.Leaderboard => VCGames.LiveOps.Analytics.Game.ElementId.BtnLeaderboard,
                _ => null,
            };
            if (elementId != null)
                BallSort.Analytics.GameScreenAnalytics.Click(elementId);

            PageManager.Instance.Open(pageId);
        }
    }
}