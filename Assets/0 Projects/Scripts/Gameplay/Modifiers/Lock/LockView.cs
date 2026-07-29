using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.GameData;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LockView : MonoBehaviour
    {
        private const string IdleState = "PadlockIdleAnimation";
        private const string CloseState = "PadlockCloseAnimation";

        [SerializeField] private List<Renderer> lockRenderer;
        [SerializeField] private Transform keyPivot;
        [SerializeField] private Transform keyParent;
        [SerializeField] private ColorConfigDb colorConfigDb;
        [SerializeField] private Animator animator;

        private Vector3 _originalScale;
        private Coroutine _unlockRoutine;

        public Transform KeyPivot => keyPivot;
        public Transform KeyParent => keyParent;

        private void Awake()
        {
            _originalScale = transform.localScale;
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
        }

        private void OnDisable()
        {
            if (_unlockRoutine != null)
            {
                StopCoroutine(_unlockRoutine);
                _unlockRoutine = null;
            }
        }

        public void SetUp(int colorId)
        {
            transform.localScale = _originalScale; // Reset scale for pool reuse
            if (lockRenderer != null && colorConfigDb != null)
            {
                lockRenderer.ForEach(x => x.sharedMaterial = colorConfigDb.GetKeyMaterial(colorId));
            }

            if (animator != null) animator.Play(IdleState, 0, 0f);
        }

        public void PlayUnlockAnimation(Action onComplete)
        {
            if (_unlockRoutine != null) StopCoroutine(_unlockRoutine);
            _unlockRoutine = StartCoroutine(UnlockRoutine(onComplete));
        }

        private IEnumerator UnlockRoutine(Action onComplete)
        {
            if (animator == null)
            {
                onComplete?.Invoke();
                yield break;
            }

            animator.Play(CloseState, 0, 0f);
            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(CloseState))
                yield return null;

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;

            _unlockRoutine = null;
            onComplete?.Invoke();
        }
    }
}
