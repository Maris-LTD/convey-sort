using UnityEngine;

namespace Games.Core.Ui
{
    public class SafeArea : MonoBehaviour
    {
        RectTransform panel;

        void Awake()
        {
            panel = GetComponent<RectTransform>();

            Rect safeArea = Screen.safeArea;

            Vector2 min = safeArea.position;
            Vector2 max = safeArea.position + safeArea.size;

            min.x /= Screen.width;
            min.y /= Screen.height;

            max.x /= Screen.width;
            max.y /= Screen.height;

            panel.anchorMin = min;
            panel.anchorMax = max;
        }
    }
}
