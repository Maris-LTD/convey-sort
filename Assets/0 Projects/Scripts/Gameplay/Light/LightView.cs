using System;
using BallSort.Gameplay.Events;
using Electron.Eject;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class LightView : MonoBehaviour
    {
        [SerializeField] private TMP_Text numberText;
        [SerializeField] private bool isHandleGetPosition = true;

        // Read-only access for the map authoring tools to show a "0/number" preview at edit time.
        public TMP_Text NumberText => numberText;

        private IDisposable _subscription;
        private IDisposable _requestSubscription;

        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;

        private void OnEnable()
        {
            _subscription = _eventBus.SubscribeAsDisposable<MoversCountChangedEvent>(UpdateMoversCount);
            if (isHandleGetPosition)
            {
                _requestSubscription =
                    _requestBus.RegisterHandlerAsDisposable<GetLightViewPositionRequest, Vector3>(
                        HandleGetPositionRequest);
            }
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