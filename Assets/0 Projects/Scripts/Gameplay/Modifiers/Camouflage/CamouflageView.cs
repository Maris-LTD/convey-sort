using Games.Core.Services;
using System;
using BallSort.GameData;
using BallSort.Global;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Lớp vỏ ngụy trang bọc ngoài ball. Prefab tuỳ chọn: chưa có art thì CamouflageMoverViewModifier
    /// chỉ đổi material của ball, có prefab "Mechanics/CamouflageView" thì nó được bọc thêm vỏ này.
    /// </summary>
    public class CamouflageView : MonoBehaviour
    {
        [Inject] private readonly IVfxSpawnService _vfxSpawnService;

        [SerializeField] private GameObject shellVisual;
        [SerializeField] private Renderer[] tintedRenderers;
        [SerializeField] private GameObject peelVfxPrefab;

        [Header("Peel Animation")]
        [SerializeField] private float peelDuration = 0.25f;
        [SerializeField] private float scaleUpFactor = 1.35f;

        private Vector3 _initialScale;
        private Vector3 _initialPosition;
        private Sequence _peelSequence;

        private void Awake()
        {
            _initialScale = transform.localScale;
            _initialPosition = transform.localPosition;
        }

        private void OnEnable()
        {
            ResetVisual();
        }

        private void OnDisable()
        {
            _peelSequence?.Kill();
        }

        private void ResetVisual()
        {
            _peelSequence?.Kill();
            transform.localScale = _initialScale;
            transform.localPosition = _initialPosition;
            if (shellVisual != null) shellVisual.SetActive(true);
        }

        public void SetUp(int camoColorId, ColorConfigDb colorConfigDb)
        {
            if (colorConfigDb == null || tintedRenderers == null || camoColorId == -1) return;

            var material = colorConfigDb.GetCamouflageMaterial(camoColorId);
            if (material == null) material = colorConfigDb.GetMainMaterial(camoColorId);
            if (material == null) return;

            foreach (var renderer in tintedRenderers)
            {
                if (renderer != null) renderer.sharedMaterial = material;
            }
        }

        public void Open(Action onComplete = null)
        {
            if (peelVfxPrefab != null && _vfxSpawnService != null)
            {
                _vfxSpawnService.Play(peelVfxPrefab, transform.position);
            }

            _peelSequence?.Kill();
            _peelSequence = DOTween.Sequence();
            _peelSequence.Join(transform.DOScale(_initialScale * scaleUpFactor, peelDuration).SetEase(Ease.OutQuad));
            _peelSequence.Insert(0, transform.DOLocalMoveZ(_initialPosition.z - 0.5f, peelDuration).SetEase(Ease.OutQuad));
            _peelSequence.OnComplete(() =>
            {
                if (shellVisual != null) shellVisual.SetActive(false);
                onComplete?.Invoke();
            });
        }
    }
}
