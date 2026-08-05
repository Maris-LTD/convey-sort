using System;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    public class UIStreak : MonoBehaviour
    {
        [SerializeField] private RectTransform[] _streakItems;
        [SerializeField] private TextMeshProUGUI[] _streakTexts;
        [SerializeField] private RectTransform _currentItem;
        [SerializeField] private TextMeshProUGUI _streakText;
        [SerializeField] private bool _hasAnimation;
        [SerializeField] private float sequenceDelay = 1;

        [Header("Tooltip")]
        [Tooltip("Object tooltip (bg + text), child của Streak. Ẩn/hiện bằng scale như " +
                 "_previewLabel của JourneyItemBase nên cứ để active, scale 0 trong prefab.")]
        [SerializeField] private Transform _tooltipPanel;
        [SerializeField] private TextMeshProUGUI _tooltipText;
        [Tooltip("Text riêng cho từng mốc (index 0 = x1). Ô nào để trống thì dùng Tooltip Format.")]
        [SerializeField] private string[] _tooltipTexts;
        [Tooltip("{0} = số win liên tiếp, {1} = số crown. Dùng khi crown > 1.")]
        [SerializeField] private string _tooltipFormat = "Beat a level to earn {1} Crowns.";
        [Tooltip("Bản số ít, dùng khi crown = 1 (mốc x1).")]
        [SerializeField] private string _tooltipFormatSingle = "Beat a level to earn {1} Crown.";
        [SerializeField] private float _tooltipHold = 1f;
        [SerializeField] private float _tooltipScaleDuration = 0.3f;
        [Tooltip("Offset của tooltip so với item được bấm, theo local space của item.")]
        [SerializeField] private Vector2 _tooltipOffset = new Vector2(0f, 90f);
        [Tooltip("Vùng giới hạn để tooltip không tràn ra ngoài (thường là Content của popup). " +
                 "Để trống = dùng RectTransform của root Canvas.")]
        [SerializeField] private RectTransform _tooltipBounds;
        [SerializeField] private float _tooltipEdgePadding = 20f;
        [Tooltip("Góc lật khi tooltip tràn biên. Mặc định lật ngang quanh trục Y; ẩn xong reset về 0.")]
        [SerializeField] private Vector3 _tooltipFlipEuler = new Vector3(0f, 180f, 0f);
        [Tooltip("Điểm trên tooltip sẽ dính vào item, tính theo rect của tooltip: " +
                 "(0,1) = góc trên-trái (chỗ mũi tooltip), (1,1) = góc trên-phải, (0.5,0) = giữa cạnh dưới. " +
                 "Không dùng pivot nên lật 180° là mũi tự đổi bên, thân nhả vào trong.")]
        [SerializeField] private Vector2 _tooltipAnchor = new Vector2(0f, 1f);

        private const float StepDelay = 0.15f;
        private const string ShownStreakKey = "MagicStreak_ShownStreak";

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private Tween _moveTween;
        private Tween _sizeTween;
        private Sequence _tooltipSeq;
        private readonly Vector3[] _tooltipCorners = new Vector3[4];

        private void Awake()
        {
            InitTexts();
            SetStreak(_magicStreakController.CurrentStreak);
        }

        private void OnEnable()
        {
            HideTooltipImmediate();

            var newStreak = _magicStreakController.CurrentStreak;
            if (_hasAnimation && newStreak > 0 && !IsMaxStreakAlreadyShown(newStreak))
            {
                SetStreak(newStreak - 1);
                TweenToStreak(newStreak, sequenceDelay);
            }
            else
            {
                SetStreak(newStreak);
            }

            MarkShown(newStreak);
        }

        // Ở max streak, count không tăng nữa nên mỗi lần mở UI sẽ diễn lại anim 4->5 vô nghĩa.
        private bool IsMaxStreakAlreadyShown(int streak)
        {
            return streak >= _streakItems.Length && PlayerPrefs.GetInt(ShownStreakKey, 0) >= streak;
        }

        private void MarkShown(int streak)
        {
            if (PlayerPrefs.GetInt(ShownStreakKey, 0) == streak) return;
            PlayerPrefs.SetInt(ShownStreakKey, streak);
        }

        public void SetStreak(int streak)
        {
            KillTweens();

            int index = ItemIndex(streak);
            if (index < 0 || index >= _streakItems.Length) return;

            var targetItem = _streakItems[index];
            _currentItem.anchoredPosition = targetItem.anchoredPosition;
            _currentItem.sizeDelta = targetItem.rect.size + new Vector2(30, 63);
            _streakText.text = "x" + MagicStreakEventController.GetMultiplier(streak);
        }

        public void TweenToStreak(int targetStreak, float delay = 0, Action onComplete = null)
        {
            KillTweens();

            int index = ItemIndex(targetStreak);
            if (index < 0 || index >= _streakItems.Length)
            {
                onComplete?.Invoke();
                return;
            }

            var targetItem = _streakItems[index];
            var targetPos = targetItem.anchoredPosition;
            var targetSize = targetItem.rect.size + new Vector2(30, 63);

            _moveTween = _currentItem.DOAnchorPos(targetPos, StepDelay)
                .SetEase(Ease.InOutSine)
                .SetDelay(delay)
                .SetLink(_currentItem.gameObject);

            _sizeTween = _currentItem.DOSizeDelta(targetSize, StepDelay)
                .SetEase(Ease.InOutSine)
                .SetDelay(delay)
                .SetLink(_currentItem.gameObject)
                .OnComplete(() =>
                {
                    _streakText.text = "x" + MagicStreakEventController.GetMultiplier(targetStreak);
                    onComplete?.Invoke();
                });
        }

        /// <summary>
        /// Click rơi vào item nào thì show tooltip của item đó.
        /// Trả về false nếu click không nằm trên item nào (để caller tự xử lý tiếp).
        /// </summary>
        public bool TryShowTooltip(PointerEventData eventData)
        {
            int index = FindItemIndex(eventData);
            if (index < 0)
                return false;

            ShowTooltip(index);
            return true;
        }

        /// <param name="index">0 = mốc x1, 1 = mốc kế tiếp...</param>
        public void ShowTooltip(int index)
        {
            if (_tooltipPanel == null || _tooltipText == null) return;
            if (index < 0 || index >= _streakItems.Length) return;

            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);

            // Bấm item khác lúc tooltip đang hiện: ẩn ngay cái cũ rồi hiện cái mới,
            // không chờ nó tự tắt xong.
            _tooltipSeq?.Kill();
            DOTween.Kill(_tooltipPanel);

            _tooltipText.text = GetTooltipText(index);
            PlaceTooltip(_streakItems[index]);

            _tooltipPanel.localScale = Vector3.zero;

            _tooltipSeq = DOTween.Sequence()
                .Append(_tooltipPanel.DOScale(1f, _tooltipScaleDuration).SetEase(Ease.OutBack)
                    .SetLink(_tooltipPanel.gameObject).SetTarget(_tooltipPanel))
                .AppendInterval(_tooltipHold)
                .Append(_tooltipPanel.DOScale(0f, _tooltipScaleDuration).SetEase(Ease.InBack)
                    .SetLink(_tooltipPanel.gameObject).SetTarget(_tooltipPanel))
                .AppendCallback(ResetTooltipFlip); // ẩn xong về rotation 0, lần bấm sau tính lại
        }

        /// <summary>
        /// Đặt tooltip trên item vừa bấm: mặc định giữ nguyên rotation như prefab, chỉ khi
        /// tràn biên mới lật 180° để thân tooltip nhả sang phía còn lại. Mỗi lần bấm tính lại
        /// từ trạng thái mặc định (rotation đã được reset lúc ẩn).
        /// </summary>
        private void PlaceTooltip(RectTransform item)
        {
            ResetTooltipFlip();

            if (_tooltipPanel is not RectTransform rect)
            {
                _tooltipPanel.position = item.TransformPoint(new Vector3(_tooltipOffset.x, _tooltipOffset.y, 0f));
                return;
            }

            // Phải đo ở scale 1 (đang là 0 sau lần hiện trước) và sau khi layout/size fitter
            // cập nhật theo text mới, không thì đo ra size sai.
            rect.localScale = Vector3.one;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            PlaceTooltipAt(rect, TooltipTarget(item, flipped: false));

            RectTransform bounds = GetTooltipBounds();
            if (bounds == null) return;

            if (Mathf.Approximately(HorizontalOverflow(rect, bounds), 0f)) return;

            // Tràn biên -> lật, text counter-rotate để vẫn đọc được, rồi neo lại:
            // điểm neo bị mirror theo nên mũi tooltip đổi bên và thân nhả vào trong.
            Quaternion flip = Quaternion.Euler(_tooltipFlipEuler);
            rect.localRotation = flip;

            if (_tooltipText != null)
                _tooltipText.transform.localRotation = Quaternion.Inverse(flip);

            PlaceTooltipAt(rect, TooltipTarget(item, flipped: true));
        }

        /// <summary>
        /// Điểm neo trên item. Khi lật thì offset ngang cũng phải lấy đối xứng, không thì mũi
        /// tooltip lệch đúng 2 * offset.x so với bên chưa lật.
        /// </summary>
        private Vector3 TooltipTarget(RectTransform item, bool flipped)
        {
            float offsetX = flipped ? -_tooltipOffset.x : _tooltipOffset.x;

            return item.TransformPoint(new Vector3(offsetX, _tooltipOffset.y, 0f));
        }

        /// <summary>
        /// Đặt tooltip sao cho điểm <see cref="_tooltipAnchor"/> trên rect của nó trùng với
        /// <paramref name="target"/>. Không phụ thuộc pivot nên lật 180° vẫn neo đúng chỗ.
        /// </summary>
        private void PlaceTooltipAt(RectTransform rect, Vector3 target)
        {
            rect.position = target;

            Rect r = rect.rect;
            Vector3 localAnchor = new Vector3(
                Mathf.Lerp(r.xMin, r.xMax, _tooltipAnchor.x),
                Mathf.Lerp(r.yMin, r.yMax, _tooltipAnchor.y),
                0f);

            rect.position += target - rect.TransformPoint(localAnchor);
        }

        private void ResetTooltipFlip()
        {
            if (_tooltipPanel != null)
                _tooltipPanel.localRotation = Quaternion.identity;

            if (_tooltipText != null)
                _tooltipText.transform.localRotation = Quaternion.identity;
        }

        /// <returns>&gt; 0 = tràn biên phải bấy nhiêu, &lt; 0 = tràn biên trái, 0 = nằm trong.</returns>
        private float HorizontalOverflow(RectTransform rect, RectTransform bounds)
        {
            rect.GetWorldCorners(_tooltipCorners);

            float left = bounds.InverseTransformPoint(_tooltipCorners[0]).x;
            float right = bounds.InverseTransformPoint(_tooltipCorners[2]).x;

            Rect area = bounds.rect;
            float overRight = right - (area.xMax - _tooltipEdgePadding);
            float overLeft = (area.xMin + _tooltipEdgePadding) - left;

            if (overRight > 0f) return overRight;
            if (overLeft > 0f) return -overLeft;

            return 0f;
        }

        private RectTransform GetTooltipBounds()
        {
            if (_tooltipBounds != null) return _tooltipBounds;

            var canvas = GetComponentInParent<Canvas>();
            return canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
        }

        private int FindItemIndex(PointerEventData eventData)
        {
            for (int i = 0; i < _streakItems.Length; i++)
            {
                if (_streakItems[i] == null)
                    continue;

                if (RectTransformUtility.RectangleContainsScreenPoint(
                        _streakItems[i], eventData.position, eventData.pressEventCamera))
                    return i;
            }

            return -1;
        }

        private string GetTooltipText(int index)
        {
            if (_tooltipTexts != null && index < _tooltipTexts.Length && !string.IsNullOrEmpty(_tooltipTexts[index]))
                return _tooltipTexts[index];

            int streak = index + 1;
            int crowns = MagicStreakEventController.GetMultiplier(streak);
            string format = crowns == 1 ? _tooltipFormatSingle : _tooltipFormat;

            return string.Format(format, streak, crowns);
        }

        private void HideTooltipImmediate()
        {
            _tooltipSeq?.Kill();
            _tooltipSeq = null;

            ResetTooltipFlip();

            if (_tooltipPanel != null)
                _tooltipPanel.localScale = Vector3.zero;
        }

        private void InitTexts()
        {
            int textCount = Mathf.Min(_streakTexts.Length, MagicStreakEventController.StreakMultipliers.Length);
            for (var i = 0; i < textCount; i++)
            {
                _streakTexts[i].text = "x" + MagicStreakEventController.StreakMultipliers[i];
            }
        }

        private int ItemIndex(int streak)
        {
            return Mathf.Clamp(streak - 1, 0, _streakItems.Length - 1);
        }

        private void KillTweens()
        {
            _moveTween?.Kill();
            _sizeTween?.Kill();
        }

        private void OnDisable()
        {
            HideTooltipImmediate();
        }

        private void OnDestroy()
        {
            KillTweens();
            HideTooltipImmediate();
        }
    }
}