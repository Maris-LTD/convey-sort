using System;
using UnityEngine;

namespace BallSort.GameFlow
{
    public abstract class ABaseWinSequenceStep : MonoBehaviour
    {
        public abstract void Run(Action onComplete);
        public abstract void ResetStep();
    }
}
