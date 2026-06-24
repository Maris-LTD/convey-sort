using System;
using UnityEngine;
using VcGame.Gameplay.Services;

namespace VcGame.Tutorial
{
    public abstract class ABaseTutorialStep : MonoBehaviour
    {
        [SerializeField] protected float delayAfterStep = 0f;

        public Action onNextStep;

        public float DelayAfterStep => delayAfterStep;

        public abstract void Initialize();
        public abstract void Dispose();
        public abstract void Run();
        public abstract void End();
    }
}