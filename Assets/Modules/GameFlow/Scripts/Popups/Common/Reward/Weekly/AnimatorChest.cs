using System;
using System.Collections.Generic;
using DG.Tweening;
using Spine;
using Spine.Unity;
using UnityEngine;
using Sequence = DG.Tweening.Sequence;

namespace Games.Modules.GameFlow
{
    [RequireComponent(typeof(RectTransform))]
    public class AnimatorChest : MonoBehaviour
    {
        [Header("Visual")]
        [SerializeField] private SkeletonGraphic chestSpine;
        [SerializeField] private List<string> rankSkinNames = new();
        [SerializeField] private GameObject openVfx;

        [Header("Spine Animations")]
        [SerializeField] private string closedAnimation = "Idle";
        [SerializeField] private string openAnimation = "Open";
        [SerializeField] private string openedIdleAnimation = "Open_Idle";
        [SerializeField, Min(0f)] private float mixDuration = 0.15f;

        [Header("Fly")]
        [SerializeField] private float flyDuration = 1.1f;
        [SerializeField] private AnimationCurve moveEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve scaleEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private float jumpPower = 320f;
        [SerializeField, Min(1)] private int jumpCount = 1;
        [SerializeField] private float closedHoldDuration = 0.45f;

        [Header("Shake")]
        [SerializeField] private float shakeDuration = 0.4f;
        [SerializeField] private float shakeStrength = 12f;
        [SerializeField] private int shakeVibrato = 20;

        [Header("Open")]
        [Tooltip("Quà bắt đầu bung ra sau khi mở rương bao lâu. <= 0 thì đợi hết animation open — " +
                 "clip thường có đuôi giữ pose khá dài nên sẽ trễ.")]
        [SerializeField] private float rewardRevealDelay;

        private const float FallbackOpenDuration = 0.35f;

        private const float ScaleProbeLength = 100f;

        private RectTransform _chestRect;
        private Vector2 _targetAnchoredPos;
        private Vector3 _targetScale;
        private bool _cached;

        public event Action OnOpened;

        public Vector3 TargetWorldPosition { get; private set; }

        private float RevealDelay
        {
            get
            {
                if (rewardRevealDelay > 0f)
                    return rewardRevealDelay;

                Spine.Animation anim = chestSpine != null && chestSpine.SkeletonData != null
                    ? chestSpine.SkeletonData.FindAnimation(openAnimation)
                    : null;

                return anim?.Duration ?? FallbackOpenDuration;
            }
        }

        private void Awake()
        {
            EnsureCached();
        }

        public Sequence BuildIntroSequence(RectTransform source, int rank)
        {
            EnsureCached();
            SetRank(rank);
            ResetToClosed();
            Canvas.ForceUpdateCanvases();

            TargetWorldPosition = _chestRect.TransformPoint(_chestRect.rect.center);

            MatchSource(source);

            Sequence seq = DOTween.Sequence();

            Tween move = jumpPower > 0f
                ? _chestRect.DOJumpAnchorPos(_targetAnchoredPos, jumpPower, jumpCount, flyDuration)
                : _chestRect.DOAnchorPos(_targetAnchoredPos, flyDuration);

            seq.Append(WithEase(move, moveEase));
            seq.Join(WithEase(_chestRect.DOScale(_targetScale, flyDuration), scaleEase));

            if (closedHoldDuration > 0f)
                seq.AppendInterval(closedHoldDuration);

            if (shakeDuration > 0f)
                seq.Append(_chestRect.DOShakeRotation(
                    shakeDuration, new Vector3(0f, 0f, shakeStrength), shakeVibrato));

            seq.AppendCallback(PlayOpen);
            seq.AppendInterval(RevealDelay);

            return seq;
        }

        // Curve rỗng (chưa gán key) sẽ evaluate ra 0 và làm tween đứng im, nên bỏ qua.
        private static Tween WithEase(Tween tween, AnimationCurve curve)
        {
            return curve != null && curve.length >= 2 ? tween.SetEase(curve) : tween;
        }

        private void ResetToClosed()
        {
            EnsureCached();
            Kill();

            _chestRect.anchoredPosition = _targetAnchoredPos;
            _chestRect.localScale = _targetScale;
            _chestRect.localRotation = Quaternion.identity;

            SetVfxActive(false);
            PlaySpine(closedAnimation, true);
        }

        public void Kill()
        {
            if (_chestRect != null)
                _chestRect.DOKill();
        }

        private void SetRank(int rank)
        {
            if (chestSpine == null || rankSkinNames.Count == 0)
                return;

            int skinIndex = Mathf.Clamp(rank - 1, 0, rankSkinNames.Count - 1);
            ApplySkin(rankSkinNames[skinIndex]);
        }

        private void EnsureCached()
        {
            if (_cached)
                return;

            _cached = true;
            _chestRect = chestSpine != null
                ? (RectTransform)chestSpine.transform
                : (RectTransform)transform;

            _targetAnchoredPos = _chestRect.anchoredPosition;
            _targetScale = _chestRect.localScale;

            if (chestSpine != null)
                chestSpine.Initialize(false);
        }

        private void PlayOpen()
        {
            SetVfxActive(true);

            TrackEntry entry = PlaySpine(openAnimation, false);
            if (entry != null)
                entry.Complete += HandleOpenComplete;

            OnOpened?.Invoke();
        }

        // Chuyển sang idle theo event của spine, không theo timeline tween — nếu buộc vào
        // RevealDelay thì rút ngắn delay sẽ cắt ngang animation open.
        private void HandleOpenComplete(TrackEntry entry)
        {
            entry.Complete -= HandleOpenComplete;
            PlaySpine(openedIdleAnimation, true);
        }

        private TrackEntry PlaySpine(string animationName, bool loop)
        {
            if (chestSpine == null ||
                chestSpine.AnimationState == null ||
                string.IsNullOrWhiteSpace(animationName) ||
                chestSpine.SkeletonData == null ||
                chestSpine.SkeletonData.FindAnimation(animationName) == null)
            {
                return null;
            }

            TrackEntry entry = chestSpine.AnimationState.SetAnimation(0, animationName, loop);
            entry.MixDuration = mixDuration;

            return entry;
        }

        private void ApplySkin(string skinName)
        {
            if (string.IsNullOrWhiteSpace(skinName) || chestSpine.Skeleton == null)
                return;

            Skin skin = chestSpine.Skeleton.Data.FindSkin(skinName);
            if (skin == null)
                return;

            chestSpine.Skeleton.SetSkin(skin);
            chestSpine.Skeleton.SetSlotsToSetupPose();
            chestSpine.LateUpdate();
        }

        private void SetVfxActive(bool active)
        {
            if (openVfx == null)
                return;

            openVfx.SetActive(active);

            if (!active)
                return;

            var systems = openVfx.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems)
            {
                ps.Clear(true);
                ps.Play(true);
            }
        }

        private void MatchSource(RectTransform source)
        {
            _chestRect.localScale = _targetScale;

            if (source == null)
                return;

            float sourceUnit = GetScreenUnitScale(source);
            float ownUnit = GetScreenUnitScale(_chestRect);

            if (sourceUnit > 0f && ownUnit > 0f)
                _chestRect.localScale = _targetScale * (sourceUnit / ownUnit);

            RectTransform parent = _chestRect.parent as RectTransform;
            if (parent == null)
                return;

            Vector2 screen = RectTransformUtility.WorldToScreenPoint(GetCanvasCamera(source), source.position);

            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    parent, screen, GetCanvasCamera(_chestRect), out Vector3 world))
            {
                return;
            }

            _chestRect.position = world;
        }

        private static float GetScreenUnitScale(RectTransform rect)
        {
            if (rect == null)
                return 0f;

            Camera cam = GetCanvasCamera(rect);
            Vector2 origin = RectTransformUtility.WorldToScreenPoint(cam, rect.position);
            Vector2 probe = RectTransformUtility.WorldToScreenPoint(
                cam, rect.TransformPoint(new Vector3(0f, ScaleProbeLength, 0f)));

            return Vector2.Distance(origin, probe) / ScaleProbeLength;
        }

        private static Camera GetCanvasCamera(Transform target)
        {
            Canvas canvas = target.GetComponentInParent<Canvas>();
            if (canvas == null)
                return null;

            if (canvas.rootCanvas != null)
                canvas = canvas.rootCanvas;

            return canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;
        }
    }
}
