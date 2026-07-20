using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class SameColorViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private MaterialPropertyBlock _outPropertyBlock;
        private MaterialPropertyBlock _inPropertyBlock;
        
        private static readonly int TintRId = Shader.PropertyToID("_TintR");
        private static readonly int TintBId = Shader.PropertyToID("_TintB");
        
        private readonly List<Material> _mainMaterial = new();
        private HolderView _view;

        private void Awake()
        {
            _outPropertyBlock = new MaterialPropertyBlock();
            _inPropertyBlock = new MaterialPropertyBlock();
        }

        public void Bind(HolderView view, IHolderModifier ownedModifier)
        {
            _view = view;
            if (ownedModifier is SameColorHolderModifier owned)
            {
                // var materialToChange = view.colorConfig.GetMainMaterial(owned.RequiredColor);
                // foreach (var holderRenderer in view.HolderRenderers)
                // {
                //     _mainMaterial.Add(holderRenderer.sharedMaterial);
                //     holderRenderer.sharedMaterial = materialToChange;
                // }
                
                var color = view.colorConfig.GetColor(owned.RequiredColor);
            
                view.BoxOut.GetPropertyBlock(_outPropertyBlock);
                view.BoxIn.GetPropertyBlock(_inPropertyBlock);
                _outPropertyBlock.SetColor(TintBId, color);
                _inPropertyBlock.SetColor(TintRId, color);
                view.BoxOut.SetPropertyBlock(_outPropertyBlock);
                view.BoxIn.SetPropertyBlock(_inPropertyBlock);
            }
        }

        public void Unbind()
        {
            _outPropertyBlock.Clear();
            _inPropertyBlock.Clear();
            _view.BoxOut.SetPropertyBlock(_outPropertyBlock);
            _view.BoxIn.SetPropertyBlock(_inPropertyBlock);
            
            _view = null;
            _mainMaterial.Clear();
        }
    }
}