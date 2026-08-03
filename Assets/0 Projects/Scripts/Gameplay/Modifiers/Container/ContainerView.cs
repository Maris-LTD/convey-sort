using System;
using System.Collections;
using BallSort.GameData;
using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ContainerView : MonoBehaviour
    {
        private const string IdleState = "ContainerIdle";
        private const string OpenState = "ContainerClose";

        [SerializeField] private Renderer mainRequiredColor;
        [SerializeField] private ColorConfigDb colorConfigDb;
        [SerializeField] private Animator animator;

        [Header("Animation Configs")]
        [SerializeField] private float scaleDuration = 0.4f;
        [SerializeField] private AnimationCurve scaleCurve;

        private Tween _colorTween;
        private Coroutine _openRoutine;
        private MaterialPropertyBlock _propBlock;
        private static readonly int _outlineWidthId = Shader.PropertyToID("_OutlineWidth");

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            _propBlock = new MaterialPropertyBlock();
        }

        private void OnDisable()
        {
            _colorTween?.Kill();
            if (_openRoutine != null)
            {
                StopCoroutine(_openRoutine);
                _openRoutine = null;
            }
        }

        public void SetUp(int requiredColor)
        {
            _propBlock ??= new MaterialPropertyBlock();
            
            mainRequiredColor.sharedMaterial = colorConfigDb.GetMainMaterial(requiredColor);
            mainRequiredColor.transform.localScale = Vector3.one;
            
            mainRequiredColor.GetPropertyBlock(_propBlock);
            _propBlock.SetFloat(_outlineWidthId, 2);
            mainRequiredColor.SetPropertyBlock(_propBlock);

            if (animator != null) animator.Play(IdleState, 0, 0f);
        }

        public void Open(Action onComplete = null)
        {
            if (_openRoutine != null) StopCoroutine(_openRoutine);
            _openRoutine = StartCoroutine(OpenRoutine(onComplete));
        }

        private IEnumerator OpenRoutine(Action onComplete)
        {
            _colorTween?.Kill();
            _colorTween = mainRequiredColor.transform.DOScale(0f, scaleDuration).SetEase(scaleCurve);

            if (animator == null)
            {
                _openRoutine = null;
                onComplete?.Invoke();
                yield break;
            }

            animator.Play(OpenState, 0, 0f);
            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(OpenState))
                yield return null;

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;

            _openRoutine = null;
            onComplete?.Invoke();
        }
    }
}
