using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class UIFlyPosition
    {
        public static Camera CanvasCamera(RectTransform rect)
        {
            if (rect == null)
                return null;

            Canvas canvas = rect.GetComponentInParent<Canvas>();
            if (canvas == null)
                return null;

            canvas = canvas.rootCanvas;
            return canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;
        }

        public static Vector2 ToLocalPoint(RectTransform target, RectTransform root, Camera rootCamera)
        {
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(CanvasCamera(target), target.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, rootCamera, out Vector2 local);
            return local - root.rect.center;
        }
    }
}
