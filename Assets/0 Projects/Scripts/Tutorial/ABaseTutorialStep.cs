using UnityEngine;

namespace VcGame.Tutorial
{
    public abstract class ABaseTutorialStep : MonoBehaviour
    {
        public abstract void Initialize();
        public abstract void Dispose();
        public abstract void Run();
        public abstract void End();
    }
}