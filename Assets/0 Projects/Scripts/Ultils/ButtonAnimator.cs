using System;
using DG.Tweening;
using Electron.Eject;
using MNV;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.Utils
{
    public enum ButtonAnimTrigger
    {
        OnPress,
        OnClick,
        Manual
    }

    [Serializable]
    public class ButtonScaleTween
    {
        public bool enabled = true;
        public Vector3 multiplier = new Vector3(0.9f, 0.9f, 0.9f);
        public float duration = 0.1f;
        public Ease ease = Ease.OutQuad;

        public Tween Build(Transform t, Vector3 baseScale, bool pressed)
        {
            Vector3 target = pressed ? Vector3.Scale(baseScale, multiplier) : baseScale;
            return t.DOScale(target, duration).SetEase(ease);
        }
    }

    [Serializable]
    public class ButtonMoveTween
    {
        public bool enabled;
        public Vector3 offset = Vector3.zero;
        public float duration = 0.1f;
        public Ease ease = Ease.OutQuad;

        public Tween Build(Transform t, Vector3 basePos, bool pressed)
        {
            Vector3 target = pressed ? basePos + offset : basePos;
            return t.DOLocalMove(target, duration).SetEase(ease);
        }
    }

    [Serializable]
    public class ButtonRotationTween
    {
        public bool enabled;
        public Vector3 offsetEuler = Vector3.zero;
        public float duration = 0.1f;
        public Ease ease = Ease.OutQuad;

        public Tween Build(Transform t, Vector3 baseEuler, bool pressed)
        {
            Vector3 target = pressed ? baseEuler + offsetEuler : baseEuler;
            return t.DOLocalRotate(target, duration).SetEase(ease);
        }
    }

    public class ButtonAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [Header("Trigger")]
        [SerializeField] private ButtonAnimTrigger trigger = ButtonAnimTrigger.OnPress;
        [SerializeField] private bool ignoreTimeScale = true;
        [SerializeField] private Transform target;
        
        [Header("Tweens")]
        [SerializeField] private ButtonScaleTween scale = new ButtonScaleTween();
        [SerializeField] private ButtonMoveTween move = new ButtonMoveTween();
        [SerializeField] private ButtonRotationTween rotation = new ButtonRotationTween();

        [Header("Haptic")]
        [SerializeField] private bool haptic = true;
        [SerializeField] private HapticType hapticType = HapticType.Selection;

        [Inject] private readonly IGameHaptic _gameHaptic;

        private Transform _t;
        private Button _button;
        private Vector3 _baseScale;
        private Vector3 _basePosition;
        private Vector3 _baseEuler;
        private Sequence _sequence;

        private void Awake()
        {
            _t = target == null ? transform : target;
            _button = GetComponent<Button>();
            _baseScale = _t.localScale;
            _basePosition = _t.localPosition;
            _baseEuler = _t.localEulerAngles;
        }

        private void OnDisable()
        {
            KillSequence();
            ResetToBase();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (trigger != ButtonAnimTrigger.OnPress || !Interactable()) return;
            AnimateTo(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (trigger != ButtonAnimTrigger.OnPress) return;
            AnimateTo(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (trigger != ButtonAnimTrigger.OnClick || !Interactable()) return;
            Play();
        }

        public void Play()
        {
            TryHaptic();
            KillSequence();
            _sequence = NewSequence()
                .Append(BuildHalf(true))
                .Append(BuildHalf(false));
        }

        private void AnimateTo(bool pressed)
        {
            if (pressed) TryHaptic();
            KillSequence();
            _sequence = NewSequence().Append(BuildHalf(pressed));
        }

        private void TryHaptic()
        {
            if (haptic && _gameHaptic != null) _gameHaptic.Play(hapticType);
        }

        private Sequence BuildHalf(bool pressed)
        {
            Sequence half = DOTween.Sequence();
            if (scale.enabled) half.Join(scale.Build(_t, _baseScale, pressed));
            if (move.enabled) half.Join(move.Build(_t, _basePosition, pressed));
            if (rotation.enabled) half.Join(rotation.Build(_t, _baseEuler, pressed));
            return half;
        }

        private Sequence NewSequence()
        {
            return DOTween.Sequence().SetTarget(_t).SetUpdate(ignoreTimeScale);
        }

        private bool Interactable()
        {
            return _button == null || _button.interactable;
        }

        private void ResetToBase()
        {
            _t.localScale = _baseScale;
            _t.localPosition = _basePosition;
            _t.localEulerAngles = _baseEuler;
        }

        private void KillSequence()
        {
            if (_sequence != null && _sequence.IsActive())
            {
                _sequence.Kill();
            }
            _sequence = null;
        }
    }
}
