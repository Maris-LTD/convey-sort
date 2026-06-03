using System;
using TMPro;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class LightView : MonoBehaviour
    {
        [SerializeField] private TMP_Text numberText;

        private IDisposable _subscription;

        private void OnEnable()
        {
            _subscription = GameplayEventBus.SubscribeAsDisposable<MoversCountChangedEvent>(UpdateMoversCount);
        }

        private void OnDisable()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void UpdateMoversCount(MoversCountChangedEvent evt)
        {
            if (numberText != null)
            {
                numberText.text = $"{evt.ActiveCount}/{evt.MaxCount}";
            }
        }

        public void Bind()
        {
            
        }
        
        public void SetNumber(int number)
        {
            
        }
    }
}