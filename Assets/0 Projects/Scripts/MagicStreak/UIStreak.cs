using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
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
        [SerializeField] private Transform _tooltipPanel;
        [SerializeField] private TextMeshProUGUI _tooltipText;
        [SerializeField] private string[] _tooltipTexts;
        [SerializeField] private string _tooltipFormat = "Beat a level to earn {1} Crowns.";
        [SerializeField] private string _tooltipFormatSingle = "Beat a level to earn {1} Crown.";
        [SerializeField] private float _tooltipHold = 1f;
        [SerializeField] private float _tooltipScaleDuration = 0.3f;
        [SerializeField] private Vector2 _tooltipOffset = new Vector2(0f, 90f);
        [SerializeField] private RectTransform _tooltipBounds;
        [SerializeField] private float _tooltipEdgePadding = 20f;
        [SerializeField] private Vector3 _tooltipFlipEuler = new Vector3(0f, 180f, 0f);
        [SerializeField] private Vector2 _tooltipAnchor = new Vector2(0f, 1f);

        [Header("Lose Loop")]
        [SerializeField] private float _loseDownDuration = 0.35f;
        [SerializeField] private float _loseHold = 0.4f;
        [SerializeField] private float _losePunchScale = 1.12f;

        private const float StepDelay = 0.15f;
        private const string ShownStreakKey = "MagicStreak_ShownStreak";

        [Inject] private readonly IMagicStreakController _magicStreakController;
        [Inject] private readonly IGameAudio _gameAudio;

        private Tween _moveTween;
        private Tween _sizeTween;
        private Sequence _loseLoopSeq;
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
            _currentItem.sizeDelta = ItemSize(targetItem);
            _currentItem.localScale = Vector3.one;
            ApplyText(streak);
        }

        public void TweenToStreak(int targetStreak, float delay = 0, Action onComplete = null, LoopType loopType = LoopType.Restart, int loopCount = 1)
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
                .SetLink(_currentItem.gameObject)
                .SetLoops(loopCount,  loopType);

            _sizeTween = _currentItem.DOSizeDelta(targetSize, StepDelay)
                .SetEase(Ease.InOutSine)
                .SetDelay(delay)
                .SetLink(_currentItem.gameObject)
                .OnComplete(() =>
                {
                    _streakText.text = "x" + MagicStreakEventController.GetMultiplier(targetStreak);
                    onComplete?.Invoke();
                })
                .SetLoops(loopCount,  loopType);;
        }

        public void PlayLoseLoop(int targetStreak = 0, float delay = 0f)
        {
            int currentStreak = _magicStreakController.CurrentStreak;
            SetStreak(currentStreak);

            if (delay > 0f)
            {
                _moveTween = DOVirtual.DelayedCall(delay, () => BuildLoseLoop(currentStreak, targetStreak), false)
                    .SetLink(_currentItem.gameObject);
                return;
            }

            BuildLoseLoop(currentStreak, targetStreak);
        }

        public void StopLoseLoop()
        {
            SetStreak(_magicStreakController.CurrentStreak);
        }

        private void BuildLoseLoop(int currentStreak, int targetStreak)
        {
            int fromIndex = ItemIndex(currentStreak);
            int toIndex = ItemIndex(targetStreak);
            if (fromIndex < 0 || fromIndex >= _streakItems.Length) return;

            _loseLoopSeq = DOTween.Sequence().SetLink(_currentItem.gameObject);

            // Streak 1 và 0 dùng chung item đầu tiên nên không có quãng đường để trượt, chỉ nhấn scale.
            if (fromIndex == toIndex)
            {
                _loseLoopSeq
                    .Append(_currentItem.DOScale(_losePunchScale, _loseDownDuration).SetEase(Ease.OutQuad))
                    .AppendInterval(_loseHold)
                    .AppendCallback(() => _currentItem.localScale = Vector3.one)
                    .AppendInterval(_loseHold)
                    .SetLoops(-1);
                return;
            }

            var fromItem = _streakItems[fromIndex];
            var toItem = _streakItems[toIndex];
            var fromPos = fromItem.anchoredPosition;
            var fromSize = ItemSize(fromItem);
            var toPos = toItem.anchoredPosition;
            var toSize = ItemSize(toItem);

            _loseLoopSeq
                .Append(_currentItem.DOAnchorPos(toPos, _loseDownDuration).SetEase(Ease.InOutSine))
                .Join(_currentItem.DOSizeDelta(toSize, _loseDownDuration).SetEase(Ease.InOutSine))
                .AppendCallback(() => ApplyText(targetStreak))
                .AppendInterval(_loseHold)
                .AppendCallback(() =>
                {
                    _currentItem.anchoredPosition = fromPos;
                    _currentItem.sizeDelta = fromSize;
                    ApplyText(currentStreak);
                })
                .AppendInterval(_loseHold)
                .SetLoops(-1);
        }

        private Vector2 ItemSize(RectTransform item)
        {
            return item.rect.size + new Vector2(30, 63);
        }

        private void ApplyText(int streak)
        {
            _streakText.text = "x" + MagicStreakEventController.GetMultiplier(streak);
        }

        public bool TryShowTooltip(PointerEventData eventData)
        {
            int index = FindItemIndex(eventData);
            if (index < 0)
                return false;

            ShowTooltip(index);
            return true;
        }
        
        public void ShowTooltip(int index)
        {
            if (_tooltipPanel == null || _tooltipText == null) return;
            if (index < 0 || index >= _streakItems.Length) return;

            _gameAudio?.PlaySfx((int)SfxId.ButtonClick);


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


        private void PlaceTooltip(RectTransform item)
        {
            ResetTooltipFlip();

            if (_tooltipPanel is not RectTransform rect)
            {
                _tooltipPanel.position = item.TransformPoint(new Vector3(_tooltipOffset.x, _tooltipOffset.y, 0f));
                return;
            }


            rect.localScale = Vector3.one;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            PlaceTooltipAt(rect, TooltipTarget(item, flipped: false));

            RectTransform bounds = GetTooltipBounds();
            if (bounds == null) return;

            if (Mathf.Approximately(HorizontalOverflow(rect, bounds), 0f)) return;


            Quaternion flip = Quaternion.Euler(_tooltipFlipEuler);
            rect.localRotation = flip;

            if (_tooltipText != null)
                _tooltipText.transform.localRotation = Quaternion.Inverse(flip);

            PlaceTooltipAt(rect, TooltipTarget(item, flipped: true));
        }


        private Vector3 TooltipTarget(RectTransform item, bool flipped)
        {
            float offsetX = flipped ? -_tooltipOffset.x : _tooltipOffset.x;

            return item.TransformPoint(new Vector3(offsetX, _tooltipOffset.y, 0f));
        }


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
            _loseLoopSeq?.Kill();
            _loseLoopSeq = null;
        }

        private void OnDisable()
        {
            KillTweens();
            HideTooltipImmediate();
        }

        private void OnDestroy()
        {
            KillTweens();
            HideTooltipImmediate();
        }
    }
}