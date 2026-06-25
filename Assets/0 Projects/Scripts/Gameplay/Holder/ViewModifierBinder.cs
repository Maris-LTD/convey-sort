using System.Collections.Generic;
using BallSort.Gameplay.Modifiers;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ViewModifierBinder : MonoBehaviour
    {
        private readonly List<IHolderViewModifier> _viewModifiers = new();
        private readonly List<Component> _dynamicComponents = new();

        public void Bind(HolderView holderView, IReadOnlyList<IHolderModifier> modifiers)
        {
            foreach (var modelMod in modifiers)
            {
                var viewModType = ViewModifierMapping.GetViewModifierType(modelMod.GetType());
                if (viewModType == null) continue;

                if (GetComponent(viewModType) is not IHolderViewModifier viewMod)
                {
                    var comp = gameObject.AddComponent(viewModType);
                    _dynamicComponents.Add(comp);
                    viewMod = comp as IHolderViewModifier;
                }

                if (viewMod != null)
                {
                    viewMod.Bind(holderView, modelMod);
                    _viewModifiers.Add(viewMod);
                }
            }
        }

        public void Unbind()
        {
            foreach (var viewMod in _viewModifiers)
            {
                viewMod.Unbind();
            }
            _viewModifiers.Clear();

            foreach (var comp in _dynamicComponents)
            {
                if (comp != null)
                {
                    Destroy(comp);
                }
            }
            _dynamicComponents.Clear();
        }
    }
}
