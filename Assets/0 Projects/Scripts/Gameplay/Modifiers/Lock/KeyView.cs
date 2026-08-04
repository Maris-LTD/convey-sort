using BallSort.GameData;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class KeyView : MonoBehaviour
    {
        [SerializeField] private Renderer keyRenderer;
        [SerializeField] private ColorConfigDb colorConfigDb;

        private Vector3 _originalScale;

        private void Awake()
        {
            _originalScale = transform.localScale;
        }

        public void SetUp(int colorId)
        {
            transform.localScale = _originalScale; // Reset scale for pool reuse
            if (keyRenderer != null && colorConfigDb != null)
            {
                keyRenderer.sharedMaterial = colorConfigDb.GetKeyMaterial(colorId);
            }
        }
    }
}
