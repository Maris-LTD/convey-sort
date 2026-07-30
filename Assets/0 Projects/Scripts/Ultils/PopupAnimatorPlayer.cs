using System;
using System.Collections;
using UnityEngine;

namespace BallSort.Utils
{
    public class PopupAnimatorPlayer : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string showStateName = "Show";
        [SerializeField] private string hideStateName = "Hide";
        [SerializeField] private int layerIndex;
        [SerializeField] private float safetyTimeout = 5f;

        private Coroutine _routine;
        private Action _onComplete;
        private bool _completedByEvent;

        public bool IsPlaying => _routine != null;

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
        }

        private void OnDisable()
        {
            Complete();
        }

        public void PlayShow(Action onComplete = null)
        {
            Play(showStateName, onComplete);
        }

        public void PlayHide(Action onComplete = null)
        {
            Play(hideStateName, onComplete);
        }

        public void Complete()
        {
            StopRoutine();
            var callback = _onComplete;
            _onComplete = null;
            callback?.Invoke();
        }

        // Gắn vào Animation Event ở frame cuối clip nếu muốn chốt nhịp kết thúc
        // theo ý artist thay vì chờ hết độ dài clip.
        public void NotifyAnimationComplete()
        {
            _completedByEvent = true;
        }

        private void Play(string stateName, Action onComplete)
        {
            StopRoutine();
            _onComplete = null;
            _completedByEvent = false;

            if (animator == null || string.IsNullOrEmpty(stateName) || !gameObject.activeInHierarchy)
            {
                onComplete?.Invoke();
                return;
            }

            _onComplete = onComplete;
            _routine = StartCoroutine(PlayRoutine(stateName));
        }

        private IEnumerator PlayRoutine(string stateName)
        {
            animator.Play(stateName, layerIndex, 0f);
            yield return null;

            // Đếm bằng unscaledDeltaTime để vòng lặp luôn thoát được kể cả khi
            // state không tồn tại trong controller hoặc game bị pause.
            float elapsed = 0f;
            while (!_completedByEvent && elapsed < safetyTimeout)
            {
                var state = animator.GetCurrentAnimatorStateInfo(layerIndex);
                if (state.IsName(stateName) && state.normalizedTime >= 1f) break;

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            _routine = null;
            Complete();
        }

        private void StopRoutine()
        {
            if (_routine == null) return;
            StopCoroutine(_routine);
            _routine = null;
        }
    }
}
