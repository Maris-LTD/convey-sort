using BallSort.GameData;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class MoverDisplay : MonoBehaviour
    {
        [SerializeField] private Renderer displayRenderer;
        
        [SerializeField] private ColorConfigDb colorConfigDb;
        private Mover _model;
        private MaterialPropertyBlock _propBlock;
        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

        public Renderer DisplayRenderer => displayRenderer;
        public ColorConfigDb ColorConfigDb => colorConfigDb;
        
        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
        }

        public void SetUp(Mover model)
        {
            if (_model != null)
            {
                _model.OnStateChanged -= RefreshVisual;
            }

            _model = model;

            if (_model != null)
            {
                _model.OnStateChanged += RefreshVisual;
            }

            RefreshVisual();
            ChangeClickableVisual(false);
        }

        private void RefreshVisual()
        {
            if (_model == null) return;

            int colorId = _model.ColorId;
            if (colorId == -1)
            {
            }
            else
            {
                displayRenderer.sharedMaterial = colorConfigDb.GetMainMaterial(colorId);
                displayRenderer.enabled = true;
            }
        }

        private void OnDestroy()
        {
            if (_model != null)
            {
                _model.OnStateChanged -= RefreshVisual;
            }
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