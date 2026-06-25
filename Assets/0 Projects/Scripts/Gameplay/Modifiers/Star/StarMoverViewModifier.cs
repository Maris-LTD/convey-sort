using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class StarMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private MoverView _view;
        private Mover _model;

        public void Bind(MoverView view, Mover model, ISpawner spawner)
        {
            _view = view;
            _model = model;

            // Subscribed after MoverDisplay so it re-applies the star material after RefreshVisual.
            _model.OnStateChanged += ApplyStarMaterial;
            ApplyStarMaterial();
        }

        private void ApplyStarMaterial()
        {
            if (_model == null || _view == null || _view.Display == null) return;

            int colorId = _model.ColorId;
            if (colorId == -1) return;

            var db = _view.Display.ColorConfigDb;
            if (db == null) return;

            var starMaterial = db.GetStarMaterial(colorId);
            if (starMaterial != null)
            {
                _view.Display.DisplayRenderer.sharedMaterial = starMaterial;
            }
        }

        public void Unbind()
        {
            if (_model != null)
            {
                _model.OnStateChanged -= ApplyStarMaterial;
                _model = null;
            }

            _view = null;
        }
    }
}
