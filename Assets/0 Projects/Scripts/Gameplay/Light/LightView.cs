using System;
using BallSort.Gameplay.Events;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LightView : MonoBehaviour
    {
        [SerializeField] private TMP_Text numberText;

        // Read-only access for the map authoring tools to show a "0/number" preview at edit time.
        public TMP_Text NumberText => numberText;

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