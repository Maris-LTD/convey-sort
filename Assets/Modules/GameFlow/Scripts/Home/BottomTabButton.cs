using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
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
                PageIds.Shop => GameFlowAnalytics.BtnShop,
                PageIds.Leaderboard => GameFlowAnalytics.BtnLeaderboard,
                _ => null,
            };
            if (elementId != null)
                GameFlowAnalytics.Click(elementId);

            PageManager.Instance.Open(pageId);
        }
    }
}