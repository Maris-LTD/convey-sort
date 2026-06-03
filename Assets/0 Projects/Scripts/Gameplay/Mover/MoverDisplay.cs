using UnityEngine;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class MoverDisplay : MonoBehaviour
    {
        [SerializeField] private Renderer displayRenderer;
        
        [SerializeField] private ColorConfigDb colorConfigDb;
        private MaterialPropertyBlock _propBlock;
        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
        }
        public void SetUp(MoverData data)
        {
            displayRenderer.sharedMaterial = colorConfigDb.GetMainMaterial(data.colorId);
            
            ChangeClickableVisual(false);
        }

        public void ChangeClickableVisual(bool canInteract)
        {
            // outline.SetActive(canInteract);
            displayRenderer.GetPropertyBlock(_propBlock);
            float width = canInteract ? 0.7f : 0f;
            _propBlock.SetFloat(OutlineWidthId, width);
            displayRenderer.SetPropertyBlock(_propBlock);
        }
    }
}