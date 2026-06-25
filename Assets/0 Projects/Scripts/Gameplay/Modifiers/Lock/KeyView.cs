using BallSort.GameData;
using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class KeyView : MonoBehaviour
    {
        [SerializeField] private Renderer keyRenderer;
        [SerializeField] private ColorConfigDb colorConfigDb;

        [Header("Idle Float")]
        [SerializeField] private Transform floatTarget;
        [SerializeField] private Vector3 floatOffset = new Vector3(0f, 0f, 0.2f);
        [SerializeField] private float floatDuration = 1f;
        [SerializeField] private float floatReturnDuration = 0.2f;

        private Vector3 _originalScale;
        private Vector3 _floatBasePos;
        private bool _floatCached;
        private Tween _floatTween;

        private void Awake()
        {
            _originalScale = transform.localScale;
            CacheFloatBase();
        }

        private void OnEnable()
        {
            StartFloat();
        }

        private void OnDisable()
        {
            _floatTween?.Kill();
        }

        private void CacheFloatBase()
        {
            if (_floatCached || floatTarget == null) return;
            _floatBasePos = floatTarget.localPosition;
            _floatCached = true;
        }

        public void SetUp(int colorId)
        {
            transform.localScale = _originalScale; // Reset scale for pool reuse
            if (keyRenderer != null && colorConfigDb != null)
            {
                keyRenderer.sharedMaterial = colorConfigDb.GetMainMaterial(colorId);
            }

            StartFloat();
        }

        private void StartFloat()
        {
            if (floatTarget == null) return;

            CacheFloatBase();
            _floatTween?.Kill();
            floatTarget.localPosition = _floatBasePos;
            _floatTween = floatTarget.DOLocalMove(_floatBasePos + floatOffset, floatDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        public void StopFloat()
        {
            _floatTween?.Kill();
            if (floatTarget == null || !_floatCached) return;
            _floatTween = floatTarget.DOLocalMove(_floatBasePos, floatReturnDuration).SetEase(Ease.OutQuad);
        }
    }
}
