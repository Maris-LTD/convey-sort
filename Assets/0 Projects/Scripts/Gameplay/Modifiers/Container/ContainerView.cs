using System;
using DG.Tweening;
using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class ContainerView : MonoBehaviour
    {
        [SerializeField] private Renderer mainRequiredColor;
        [SerializeField] private ColorConfigDb colorConfigDb;
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;

        [Header("Animation Configs")] [SerializeField]
        private float scaleDuration = 0.4f;
        [SerializeField] private AnimationCurve scaleCurve;
        [SerializeField] private float openDoorAnimation = 0.4f;
        
        private Sequence _openSequence;
        
        private void OnDisable()
        {
            _openSequence?.Kill();
        }

        public void SetUp(int requiredColor) 
        {
            mainRequiredColor.sharedMaterial = colorConfigDb.GetMainMaterial(requiredColor);
            
            mainRequiredColor.transform.localScale = Vector3.one;
            leftDoor.localScale = Vector3.one;
            rightDoor.localScale = Vector3.one;
        }

        public void Open(Action onComplete = null)
        {
            _openSequence?.Kill();
            _openSequence = DOTween.Sequence();
            _openSequence.Append(mainRequiredColor.transform.DOScale(0, scaleDuration).SetEase(scaleCurve));
            _openSequence.Insert(scaleDuration, leftDoor.transform.DOScale(0, openDoorAnimation));
            _openSequence.Insert(scaleDuration, rightDoor.transform.DOScale(0, openDoorAnimation));
            _openSequence.OnComplete(() => onComplete?.Invoke());
        }
    }
}