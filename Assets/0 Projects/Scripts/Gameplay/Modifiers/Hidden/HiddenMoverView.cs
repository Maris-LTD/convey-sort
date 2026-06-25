using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HiddenMoverView : MonoBehaviour, IMoverViewModifier
    {
        private readonly string _hiddenPrefabSource = "Mechanics/HiddenView";
        private GameObject _hiddenPrefab;
        private HiddenView _hiddenPrefabInstance;

        private ISpawner _spawner;
        private MoverView _view;
        private Mover _model;
        
        public void Bind(MoverView view, Mover model, ISpawner spawner)
        {
            _view = view;
            _model = model;
            _spawner = spawner;

            _model.OnStateChanged += HandleStateChanged;

            _hiddenPrefab = Resources.Load<GameObject>(_hiddenPrefabSource);
            
            HandleStateChanged();
        }

        private void HandleStateChanged()
        {
            if (_model == null) return;

            // If the mover has been revealed:
            if (_model.ColorId != -1)
            {
                if (_hiddenPrefabInstance != null)
                {
                    var instance = _hiddenPrefabInstance;
                    _hiddenPrefabInstance = null;
                    instance.Open(() => _spawner.Return(instance.gameObject));
                }
            }
            else
            {
                // If not revealed and we haven't spawned the hidden visual cover yet:
                if (_hiddenPrefabInstance == null && _hiddenPrefab != null)
                {
                    var go = _spawner.Spawn(_hiddenPrefab, _view.transform.position, _view.transform);
                    _hiddenPrefabInstance = go.GetComponent<HiddenView>();
                    if (_hiddenPrefabInstance != null)
                    {
                        _view.Display.DisplayRenderer.sharedMaterial = _hiddenPrefabInstance.HiddenMaterial;
                    }
                }
            }
        }

        public void Unbind()
        {
            if (_model != null)
            {
                _model.OnStateChanged -= HandleStateChanged;
                _model = null;
            }

            if (_hiddenPrefabInstance != null)
            {
                _spawner.Return(_hiddenPrefabInstance.gameObject);
                _hiddenPrefabInstance = null;
            }
            _view = null;
        }
    }
}