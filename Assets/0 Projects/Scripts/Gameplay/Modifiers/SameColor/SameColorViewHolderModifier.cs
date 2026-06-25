using System.Collections.Generic;
using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class SameColorViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private readonly List<Material> _mainMaterial = new();
        private HolderView _view;
        
        public void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner)
        {
            _view = view;
            if (ownedModifier is SameColorHolderModifier owned)
            {
                var materialToChange = view.colorConfig.GetMainMaterial(owned.RequiredColor);
                foreach (var holderRenderer in view.HolderRenderers)
                {
                    _mainMaterial.Add(holderRenderer.sharedMaterial);
                    holderRenderer.sharedMaterial = materialToChange;
                }   
            }
        }

        public void Unbind()
        {
            for (int i = 0; i < _view.HolderRenderers.Count; i++)
            {
                _view.HolderRenderers[i].sharedMaterial = _mainMaterial[i];
            }
            
            _view = null;
            _mainMaterial.Clear();
        }
    }
}