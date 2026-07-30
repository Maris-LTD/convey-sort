using System;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Utils
{
   
    public class TouchEffectView : MonoBehaviour
    {
        [SerializeField] private float duration = 0.35f;

        [Header("Spine VFX")]
        [SerializeField] private SkeletonGraphic skeleton;
        [SerializeField] private string spineAnimation;
        [SerializeField] private bool useSpineDuration = true;

        [Header("Tween")]
        [SerializeField] private bool tweenScale = true;
        [SerializeField] private float fromScale = 0.5f;
        [SerializeField] private float toScale   = 1.3f;
        [SerializeField] private Ease  scaleEase = Ease.OutCubic;
        [SerializeField] private bool  tweenFade = true;
        [SerializeField] private Ease  fadeEase  = Ease.InQuad;

        private CanvasGroup _group;
        private ParticleSystem[] _particles;
        private Sequence _sequence;
        private Action<TouchEffectView> _onDone;

        private void Awake()
        {
            _particles = GetComponentsInChildren<ParticleSystem>(true);

            _group = GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();

            _group.blocksRaycasts = false;
            _group.interactable = false;

            foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
                graphic.raycastTarget = false;
        }

        private void OnDisable()
        {
            KillSequence();

            Finish();
        }

        public void Play(Action<TouchEffectView> onDone)
        {
            _onDone = onDone;

            KillSequence();

            _group.alpha = 1f;
            transform.localScale = Vector3.one * (tweenScale ? fromScale : 1f);

            foreach (ParticleSystem particle in _particles)
            {
                particle.Clear(true);
                particle.Play(true);
            }

            float spineDuration = PlaySpine();
            float life = useSpineDuration && spineDuration > 0f ? spineDuration : duration;

            _sequence = DOTween.Sequence().SetUpdate(true);

            if (tweenScale)
                _sequence.Insert(0f, transform.DOScale(toScale, life).SetEase(scaleEase));

            if (tweenFade)
                _sequence.Insert(0f, _group.DOFade(0f, life).SetEase(fadeEase));

            _sequence.InsertCallback(life, Finish);
        }

        private float PlaySpine()
        {
            if (skeleton == null)
                return 0f;

            if (!skeleton.IsValid)
                skeleton.Initialize(false);

            if (!skeleton.IsValid)
                return 0f;

            Spine.Animation animation = FindAnimation();
            if (animation == null)
                return 0f;

            skeleton.AnimationState.SetAnimation(0, animation, false);
            return animation.Duration;
        }

       
        private Spine.Animation FindAnimation()
        {
            Spine.SkeletonData data = skeleton.SkeletonData;
            if (data == null)
                return null;

            if (!string.IsNullOrEmpty(spineAnimation))
            {
                Spine.Animation found = data.FindAnimation(spineAnimation);
                if (found == null)
                    Debug.LogWarning($"[{name}] Spine không có animation '{spineAnimation}'.", this);

                return found;
            }

            return data.Animations.Count > 0 ? data.Animations.Items[0] : null;
        }

        public void Stop()
        {
            KillSequence();
            _onDone = null;

            foreach (ParticleSystem particle in _particles)
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            if (skeleton != null && skeleton.IsValid)
            {
                skeleton.AnimationState.ClearTracks();
                skeleton.Skeleton.SetToSetupPose();
            }
        }

        private void Finish()
        {
            
            _sequence = null;

            Action<TouchEffectView> done = _onDone;
            _onDone = null;
            done?.Invoke(this);
        }

        private void KillSequence()
        {
            if (_sequence != null && _sequence.IsActive())
                _sequence.Kill();

            _sequence = null;
        }
    }
}