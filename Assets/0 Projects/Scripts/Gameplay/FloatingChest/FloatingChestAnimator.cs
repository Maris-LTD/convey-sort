using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay.FloatingChest
{
    public class FloatingChestAnimator : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float floatDistance = 12f;
        [SerializeField] private float floatDuration = 1.2f;

        private Tween _floatTween;
        private Vector3 _baseLocalPos;
        private bool _hasBasePos;

        private void OnEnable()
        {
            Play();
        }

        private void OnDisable()
        {
            Stop();
        }

        private void OnDestroy()
        {
            Stop();
        }

        public void Play()
        {
            Stop();
            if (!Application.isPlaying)
                return;

            Transform floatTarget = target != null ? target : transform;
            if (!_hasBasePos)
            {
                _baseLocalPos = floatTarget.localPosition;
                _hasBasePos = true;
            }

            floatTarget.localPosition = _baseLocalPos;
            _floatTween = floatTarget.DOLocalMoveY(_baseLocalPos.y + floatDistance, floatDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        public void Stop()
        {
            if (_floatTween != null && _floatTween.IsActive())
            {
                _floatTween.Kill();
                _floatTween = null;
            }

            if (_hasBasePos)
            {
                Transform floatTarget = target != null ? target : transform;
                if (floatTarget != null)
                    floatTarget.localPosition = _baseLocalPos;
            }
        }
    }
}
