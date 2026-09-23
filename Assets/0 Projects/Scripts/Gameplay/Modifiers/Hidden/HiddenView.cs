using Games.Core.Services;
using System;
using BallSort.Global;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HiddenView : MonoBehaviour
    {
        [Inject] private readonly IVfxSpawnService _vfxSpawnService;

        [SerializeField] private GameObject hiddenVisual;
        [SerializeField] private SpriteRenderer questionMark;
        [SerializeField] private GameObject revealVfxPrefab;

        [Header("Reveal Animation")]
        [SerializeField] private float revealDuration = 0.3f;
        [SerializeField] private float scaleUpFactor = 1.3f;

        private Vector3 _initialScale;
        private Color _initialColor;
        private bool _cached;
        private Sequence _revealSequence;

        private void Awake()
        {
            CacheInitial();
        }

        private void OnEnable()
        {
            ResetVisual();
        }

        private void OnDisable()
        {
            _revealSequence?.Kill();
        }

        private void CacheInitial()
        {
            if (_cached || questionMark == null) return;
            _initialScale = questionMark.transform.localScale;
            _initialColor = questionMark.color;
            _cached = true;
        }

        private void ResetVisual()
        {
            _revealSequence?.Kill();
            if (!_cached) return;
            transform.localScale = Vector3.one;
            questionMark.transform.localScale = _initialScale;
            questionMark.color = _initialColor;
            hiddenVisual.SetActive(true);
        }

        public void Open(Action onComplete = null)
        {
            if (revealVfxPrefab != null && _vfxSpawnService != null)
            {
                var spawnPos = questionMark != null ? questionMark.transform.position : transform.position;
                _vfxSpawnService.Play(revealVfxPrefab, spawnPos);
            }

            if (questionMark == null)
            {
                onComplete?.Invoke();
                return;
            }
            
            hiddenVisual.SetActive(false);

            _revealSequence?.Kill();
            _revealSequence = DOTween.Sequence();
            _revealSequence.Join(questionMark.transform.DOScale(_initialScale * scaleUpFactor, revealDuration));
            _revealSequence.Join(questionMark.DOFade(0f, revealDuration));
            _revealSequence.OnComplete(() => onComplete?.Invoke());
        }
    }
}
