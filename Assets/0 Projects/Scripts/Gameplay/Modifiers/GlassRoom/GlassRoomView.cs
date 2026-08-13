using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GlassRoomView : MonoBehaviour
    {
        private const float StateWaitTimeout = 5f;

        protected virtual string IdleState => "GlassRoomIdle";
        protected virtual string OpenState => "GlassRoomClose";

        [SerializeField] private TextMeshPro countText;
        [SerializeField] private Animator animator;

        [Header("Animation Configs")]
        [SerializeField] private float openDelay = 0.2f;
        [SerializeField] private float countFadeDuration = 0.4f;

        private Tween _countTween;
        private Coroutine _openRoutine;
        private bool _idlePending;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
        }

        protected virtual void OnEnable()
        {
            if (!_idlePending) return;
            _idlePending = false;
            TryPlay(IdleState);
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
            _idlePending = !TryPlay(IdleState) && !gameObject.activeInHierarchy;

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

            if (!TryPlay(OpenState))
            {
                _openRoutine = null;
                onComplete?.Invoke();
                yield break;
            }

            yield return null;

            float elapsed = 0f;
            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(OpenState) && elapsed < StateWaitTimeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f && elapsed < StateWaitTimeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            _openRoutine = null;
            onComplete?.Invoke();
        }

        /// <summary>Skips silently when the animator is missing, inactive or lacks the state, so callers still get their completion.</summary>
        protected bool TryPlay(string stateName)
        {
            if (animator == null || !gameObject.activeInHierarchy) return false;
            if (!animator.HasState(0, Animator.StringToHash(stateName))) return false;

            animator.Play(stateName, 0, 0f);
            return true;
        }
    }
}
