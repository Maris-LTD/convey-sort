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
        private const float UnlockTimeout = 5f;

        [SerializeField] private List<Renderer> lockRenderer;
        [SerializeField] private Transform keyPivot;
        [SerializeField] private Transform keyParent;
        [SerializeField] private ColorConfigDb colorConfigDb;
        [SerializeField] private Animator animator;

        private Vector3 _originalScale;
        private Transform[] _animatedNodes;
        private Vector3[] _nodePositions;
        private Quaternion[] _nodeRotations;
        private Vector3[] _nodeScales;
        private int _keyParentChildCount;
        private Coroutine _unlockRoutine;
        private Action _pendingUnlockCallback;

        public Transform KeyPivot => keyPivot;
        public Transform KeyParent => keyParent;

        private void Awake()
        {
            _originalScale = transform.localScale;
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (keyParent != null) _keyParentChildCount = keyParent.childCount;
            CachePose();
        }

        private void OnDisable()
        {
            if (_unlockRoutine != null)
            {
                StopCoroutine(_unlockRoutine);
                _unlockRoutine = null;
            }

            // Callback là chỗ duy nhất trả key về pool; bỏ qua khi animation bị cắt sẽ để key nằm lại trong lock đã vào pool.
            var pending = _pendingUnlockCallback;
            _pendingUnlockCallback = null;
            pending?.Invoke();
        }

        public void SetUp(int colorId, bool isClearKey = true)
        {
            transform.localScale = _originalScale; // Reset scale for pool reuse
            _unlockRoutine = null;
            _pendingUnlockCallback = null;

            if (isClearKey)
            {
                ClearStaleKeys();
            }

            if (lockRenderer != null && colorConfigDb != null)
            {
                lockRenderer.ForEach(x => x.sharedMaterial = colorConfigDb.GetKeyMaterial(colorId));
            }

            if (animator != null)
            {
                animator.Rebind();
                animator.Play(IdleState, 0, 0f);
                animator.Update(0f); // Play chỉ apply ở update kế tiếp -> thiếu dòng này sẽ lộ 1 frame pose đã mở
            }

            // PadlockIdleAnimation không có curve nào nên animator không tự khôi phục TRS mà
            // PadlockCloseAnimation đã ghi (chains/BoxLid/keyParent) -> phải restore tay, nếu không lock mở vĩnh viễn.
            RestorePose();
        }

        public void PlayUnlockAnimation(Action onComplete)
        {
            if (_unlockRoutine != null) StopCoroutine(_unlockRoutine);

            if (animator == null || !gameObject.activeInHierarchy)
            {
                _unlockRoutine = null;
                _pendingUnlockCallback = null;
                onComplete?.Invoke();
                return;
            }

            _pendingUnlockCallback = onComplete;
            _unlockRoutine = StartCoroutine(UnlockRoutine());
        }

        private IEnumerator UnlockRoutine()
        {
            animator.Play(CloseState, 0, 0f);
            yield return null;

            float elapsed = 0f;
            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(CloseState) && elapsed < UnlockTimeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            var state = animator.GetCurrentAnimatorStateInfo(0);
            while (state.IsName(CloseState) && state.normalizedTime < 1f && elapsed < UnlockTimeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
                state = animator.GetCurrentAnimatorStateInfo(0);
            }

            _unlockRoutine = null;
            var callback = _pendingUnlockCallback;
            _pendingUnlockCallback = null;
            callback?.Invoke();
        }

        private void CachePose()
        {
            var nodes = GetComponentsInChildren<Transform>(true);
            int count = nodes.Length - 1;
            if (count <= 0) return;

            _animatedNodes = new Transform[count];
            _nodePositions = new Vector3[count];
            _nodeRotations = new Quaternion[count];
            _nodeScales = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                var node = nodes[i + 1];
                _animatedNodes[i] = node;
                _nodePositions[i] = node.localPosition;
                _nodeRotations[i] = node.localRotation;
                _nodeScales[i] = node.localScale;
            }
        }

        private void RestorePose()
        {
            if (_animatedNodes == null) return;

            for (int i = 0; i < _animatedNodes.Length; i++)
            {
                var node = _animatedNodes[i];
                if (node == null) continue;

                node.localPosition = _nodePositions[i];
                node.localRotation = _nodeRotations[i];
                node.localScale = _nodeScales[i];
            }
        }

        private void ClearStaleKeys()
        {
            if (keyParent == null) return;

            for (int i = keyParent.childCount - 1; i >= _keyParentChildCount; i--)
            {
                var stale = keyParent.GetChild(i);
                stale.SetParent(null);
                stale.gameObject.SetActive(false);
            }
        }
    }
}
