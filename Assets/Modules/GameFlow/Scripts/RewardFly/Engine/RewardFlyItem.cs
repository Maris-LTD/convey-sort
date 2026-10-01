using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class RewardFlyItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text amountLabel;
        [SerializeField] private Image iconImage;

        [Header("Amount text")]
        [SerializeField] private float fontSizeRatio = 0.3f;
        [SerializeField] private float minFontSize = 16f;
        [SerializeField] private float maxFontSize = 120f;

        // Item được pool dùng lại: không trả về sprite gốc khi override null thì icon của lần bay
        // trước (vd: life) còn dính lại ở lần bay sau (vd: coin/booster).
        private Sprite _defaultSprite;
        private bool _defaultCached;

        /// <param name="overrideText">Text tự do (vd: life dùng dạng thời gian). Có thì bỏ qua "xN".</param>
        public void SetAmount(int amount, bool show, string overrideText = null)
        {
            if (amountLabel == null)
                return;

            bool hasOverride = !string.IsNullOrEmpty(overrideText);

            amountLabel.gameObject.SetActive(show);
            if (!show)
                return;

            amountLabel.text = hasOverride ? overrideText : "x" + amount;
        }

        /// <summary>Font ăn theo kích thước item đang bay (item bị tween sizeDelta suốt đường bay).</summary>
        public void SetSize(Vector2 size)
        {
            if (amountLabel == null || !amountLabel.gameObject.activeSelf)
                return;

            float reference = size.y > 0f ? size.y : size.x;
            if (reference <= 0f)
                return;

            amountLabel.enableAutoSizing = false;
            amountLabel.fontSize = Mathf.Clamp(reference * fontSizeRatio, minFontSize, maxFontSize);
        }

        public void SetSprite(Sprite sprite)
        {
            if (iconImage == null)
                return;

            if (!_defaultCached)
            {
                _defaultSprite = iconImage.sprite;
                _defaultCached = true;
            }

            iconImage.sprite = sprite != null ? sprite : _defaultSprite;
        }
    }
}
