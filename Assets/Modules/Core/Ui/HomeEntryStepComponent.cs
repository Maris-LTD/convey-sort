using System.Collections;
using UnityEngine;

namespace Games.Core.Ui
{
    // Base cho step cần [SerializeField] của riêng nó: gắn component lên GameObject
    // rồi kéo vào list "Extra Entry Steps" của HomePage.
    public abstract class HomeEntryStepComponent : MonoBehaviour, IHomeEntryStep
    {
        public abstract IEnumerator Run();

        public virtual void Abort() { }
    }
}
