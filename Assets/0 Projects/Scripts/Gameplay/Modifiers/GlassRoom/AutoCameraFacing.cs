using System;
using BallSort.Gameplay.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class AutoCameraFacing : MonoBehaviour
    {
        private IDisposable _subscription;
        
        private void OnEnable()
        {
            _subscription = GameplayEventBus.SubscribeAsDisposable<LevelSetUpEvent>(LevelSetUp);
        }

        private void OnDisable()
        {
            _subscription.Dispose();
        }

        private void LevelSetUp(LevelSetUpEvent levelSetUpEvent)
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                this.transform.rotation = mainCam.transform.rotation;
            }
        }
    }
}