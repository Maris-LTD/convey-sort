using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    /// <summary>
    /// Lớp phủ trong suốt bắt tap trong lúc coin đang bay về ví trên Home.
    /// Các button trên Home đã bị disable sẵn (interactable=false) khi bay nên KHÔNG tự
    /// bắn event tap để phản hồi được; overlay này chỉ để BẮT tap và bung toast
    /// "Please wait". Tự dựng 1 canvas top-most bằng code nên không cần wire prefab/scene.
    /// </summary>
    public class CoinFlyTapGuard : MonoBehaviour, IPointerClickHandler
    {
        // Đặt cao để nằm trên mọi canvas overlay khác của Home (overlay trong suốt nên
        // không che gì; toast không phải raycast target nên vẫn hiện & không bị chặn).
        private const int SortingOrder = 30000;

        // Thời lượng toast; cũng là cửa sổ chặn re-show: tap thêm khi toast còn hiện
        // sẽ bị bỏ qua (không dồn stack), chỉ hiện lại sau khi toast trước biến mất.
        private const float ToastDuration = 1f;

        private static CoinFlyTapGuard _instance;

        [Inject] private readonly IGameToast _toast;

        private string _message = "Please wait";
        private float _nextAllowedShowTime;

        /// <summary>Bật/tắt overlay. Gọi true khi bắt đầu coin fly, false khi xong.</summary>
        public static void SetActive(bool active, string message = "Please wait")
        {
            if (active)
            {
                Ensure();
                _instance._message = string.IsNullOrEmpty(message) ? "Please wait" : message;
                _instance._nextAllowedShowTime = 0f; // phiên bay mới: cho hiện toast ngay lần tap đầu
                _instance.gameObject.SetActive(true);
                _instance.transform.SetAsLastSibling();
                return;
            }

            if (_instance != null)
                _instance.gameObject.SetActive(false);
        }

        private static void Ensure()
        {
            // Unity fake-null: nếu GO đã bị destroy thì dựng lại.
            if (_instance != null)
                return;

            var go = new GameObject("CoinFlyTapGuard");
            DontDestroyOnLoad(go);

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = SortingOrder;

            go.AddComponent<GraphicRaycaster>();

            var image = go.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0f); // hoàn toàn trong suốt
            image.raycastTarget = true;

            RectTransform rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _instance = go.AddComponent<CoinFlyTapGuard>();
            go.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_toast == null)
                return;

            // Toast trước còn đang hiện → bỏ qua tap này (chỉ hiện 1 lần, không dồn stack).
            if (Time.unscaledTime < _nextAllowedShowTime)
                return;

            _toast.Show(_message, ToastDuration);
            _nextAllowedShowTime = Time.unscaledTime + ToastDuration;
        }
    }
}
