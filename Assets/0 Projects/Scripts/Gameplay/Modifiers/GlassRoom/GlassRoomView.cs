using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace VcGame.Gameplay
{
    public class GlassRoomView : MonoBehaviour
    {
        [SerializeField] private TextMeshPro countText;
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;

        [Header("Animation Configs")] [SerializeField]
        private float openDuration = 0.4f;

        private Sequence _openSequence;

        private void OnDisable()
        {
            _openSequence?.Kill();
        }

        public void SetUp(int requiredCompletions)
        {
            if (leftDoor != null) leftDoor.localScale = Vector3.one;
            if (rightDoor != null) rightDoor.localScale = Vector3.one;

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

        public void Open(Action onComplete = null)
        {
            _openSequence?.Kill();
            _openSequence = DOTween.Sequence();

            _openSequence.SetDelay(0.2f);
            
            if (countText != null)
            {
                _openSequence.Append(countText.transform.DOScale(0, openDuration));
            }

            if (leftDoor != null)
            {
                _openSequence.Insert(openDuration, leftDoor.DOScale(0, openDuration));
            }

            if (rightDoor != null)
            {
                _openSequence.Insert(openDuration, rightDoor.DOScale(0, openDuration));
            }


            _openSequence.OnComplete(() => onComplete?.Invoke());
        }
    }
}