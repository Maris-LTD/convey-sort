using UnityEngine;

namespace VcGame.Gameplay
{
    public class HiddenView : MonoBehaviour
    {
        [SerializeField] private Material _hiddenMaterial;

        public Material HiddenMaterial => _hiddenMaterial;
    }
}