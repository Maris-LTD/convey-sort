using System;
using UnityEngine;
using VcGame.GameData;
using DG.Tweening;

namespace VcGame.Gameplay
{
    public class LockView : MonoBehaviour
    {
        [SerializeField] private Renderer lockRenderer;
        [SerializeField] private Transform keyPivot;
        [SerializeField] private ColorConfigDb colorConfigDb;

        private Vector3 _originalScale;

        public Transform KeyPivot => keyPivot;

        private void Awake()
        {
            _originalScale = transform.localScale;
        }

        public void SetUp(int colorId)
        {
            transform.localScale = _originalScale; // Reset scale for pool reuse
            if (lockRenderer != null && colorConfigDb != null)
            {
                lockRenderer.sharedMaterial = colorConfigDb.GetMainMaterial(colorId);
            }
        }

        public void PlayUnlockAnimation(Action onComplete)
        {
            // Scale down to zero and rotate slightly, then trigger callback
            transform.DOScale(Vector3.zero, 0.4f)
                .SetEase(Ease.InBack)
                .OnComplete(() => onComplete?.Invoke());
        }
    }
}