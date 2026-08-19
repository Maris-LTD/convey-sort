using System;
using System.Collections.Generic;
using BallSort.Gameplay.Modifiers;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ViewModifierBinder : MonoBehaviour
    {
        private readonly List<IHolderViewModifier> _viewModifiers = new();
        private readonly List<Component> _componentBuffer = new();

        public void Bind(HolderView holderView, IReadOnlyList<IHolderModifier> modifiers)
        {
            foreach (var modelMod in modifiers)
            {
                var viewModType = ViewModifierMapping.GetViewModifierType(modelMod.GetType());
                if (viewModType == null) continue;

                var viewMod = FindExactComponent(viewModType);
                if (viewMod == null)
                {
                    viewMod = gameObject.AddComponent(viewModType) as IHolderViewModifier;
                }
                else if (_viewModifiers.Contains(viewMod))
                {
                    continue;
                }

                if (viewMod != null)
                {
                    viewMod.Bind(holderView, modelMod);
                    _viewModifiers.Add(viewMod);
                }
            }
        }

        private IHolderViewModifier FindExactComponent(Type viewModType)
        {
            GetComponents(_componentBuffer);
            for (int i = 0; i < _componentBuffer.Count; i++)
            {
                if (_componentBuffer[i] != null && _componentBuffer[i].GetType() == viewModType)
                {
                    return _componentBuffer[i] as IHolderViewModifier;
                }
            }

            return null;
        }

        public void Unbind()
        {
            foreach (var viewMod in _viewModifiers)
            {
                viewMod.Unbind();
            }
            _viewModifiers.Clear();
        }
    }
}
