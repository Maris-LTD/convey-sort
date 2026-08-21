using UnityEngine;

namespace BallSort.Gameplay
{
    public class SameColorViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private HolderView _view;
        private Material _originalOutMaterial;
        private Material _originalInMaterial;
        private bool _materialsCaptured;

        public void Bind(HolderView view, IHolderModifier ownedModifier)
        {
            _view = view;
            if (ownedModifier is SameColorHolderModifier owned)
            {
                _originalOutMaterial = view.BoxOut.sharedMaterial;
                _originalInMaterial = view.BoxIn.sharedMaterial;
                _materialsCaptured = true;

                view.BoxOut.sharedMaterial = view.colorConfig.GetSameColorOutMaterial(owned.RequiredColor);
                // view.BoxIn.sharedMaterial = view.colorConfig.GetSameColorInMaterial(owned.RequiredColor);
            }
        }

        public void Unbind()
        {
            if (_view != null && _materialsCaptured)
            {
                _view.BoxOut.sharedMaterial = _originalOutMaterial;
                _view.BoxIn.sharedMaterial = _originalInMaterial;
            }

            _view = null;
            _originalOutMaterial = null;
            _originalInMaterial = null;
            _materialsCaptured = false;
        }
    }
}