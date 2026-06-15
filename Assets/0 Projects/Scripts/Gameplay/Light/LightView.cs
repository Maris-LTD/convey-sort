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
        private IDisposable _requestSubscription;

        private void OnEnable()
        {
            _subscription = GameplayEventBus.SubscribeAsDisposable<MoversCountChangedEvent>(UpdateMoversCount);
            _requestSubscription = GameplayRequestBus.RegisterHandlerAsDisposable<GetLightViewPositionRequest, Vector3>(HandleGetPositionRequest);
        }

        private void OnDisable()
        {
            _subscription?.Dispose();
            _subscription = null;
            _requestSubscription?.Dispose();
            _requestSubscription = null;
        }

        private Vector3 HandleGetPositionRequest(GetLightViewPositionRequest req)
        {
            return transform.position;
        }

        private void UpdateMoversCount(MoversCountChangedEvent evt)
        {
            if (numberText != null)
            {
                numberText.text = $"{evt.ActiveCount}/{evt.MaxCount}";
            }
        }
    }
}