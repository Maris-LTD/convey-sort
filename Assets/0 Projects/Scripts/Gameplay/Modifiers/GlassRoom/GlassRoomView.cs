using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GlassRoomView : MonoBehaviour
    {
        protected virtual string IdleState => "GlassRoomIdle";
        protected virtual string OpenState => "GlassRoomClose";

        [SerializeField] private TextMeshPro countText;
        [SerializeField] private Animator animator;

        [Header("Animation Configs")]
        [SerializeField] private float openDelay = 0.2f;
        [SerializeField] private float countFadeDuration = 0.4f;

        private Tween _countTween;
        private Coroutine _openRoutine;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
        }

        protected virtual void OnDisable()
        {
            _countTween?.Kill();
            if (_openRoutine != null)
            {
                StopCoroutine(_openRoutine);
                _openRoutine = null;
            }
        }

        public virtual void SetUp(int requiredCompletions)
        {
            if (animator != null) animator.Play(IdleState, 0, 0f);

            if (countText != null)
            {
                countText.gameObject.SetActive(true);
                countText.text = requiredCompletions.ToString();
                countText.transform.localScale = Vector3.one;
            }
        }

        public void UpdateCompletions(int remainingCompletions)
        {
            if (countText != null)
            {
                countText.text = remainingCompletions.ToString();
            }
        }

        public virtual void Open(Action onComplete = null)
        {
            if (_openRoutine != null) StopCoroutine(_openRoutine);
            _openRoutine = StartCoroutine(OpenRoutine(onComplete));
        }

        private IEnumerator OpenRoutine(Action onComplete)
        {
            if (openDelay > 0f) yield return new WaitForSeconds(openDelay);

            if (countText != null)
            {
                _countTween?.Kill();
                _countTween = countText.transform.DOScale(0f, countFadeDuration);
            }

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
