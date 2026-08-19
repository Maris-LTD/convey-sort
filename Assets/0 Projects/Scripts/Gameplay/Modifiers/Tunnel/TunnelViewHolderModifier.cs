using BallSort.Common.Pooling;
using UnityEngine;
using DG.Tweening;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class TunnelViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        [Inject] private readonly ISpawner _spawner;
        
        private const string TunnelViewPath = "Mechanics/Tunnel";
        private GameObject _tunnelPrefab;
        private TunnelView _tunnelInstance;

        private HolderView _view;
        private TunnelHolderModifier _modelModifier;
        
        public void Bind(HolderView view, IHolderModifier ownedModifier)
        {
            _view = view;
            _modelModifier = ownedModifier as TunnelHolderModifier;
            
            _tunnelPrefab = Resources.Load(TunnelViewPath) as GameObject;

            if (_spawner != null  && _tunnelPrefab != null)
            {
                _tunnelInstance = _spawner.Rent(_tunnelPrefab, view.transform).GetComponent<TunnelView>();
                _tunnelInstance.transform.localPosition = Vector3.zero;
                _tunnelInstance.transform.localRotation = Quaternion.identity;

                // Override slots of HolderView
                _view.OverrideSlots(_tunnelInstance.Slots);
            }

            if (_modelModifier != null)
            {
                _modelModifier.OnMoverPushedOut += HandleMoverPushedOut;
                UpdateRemainingText();
            }
            
            _view.HolderRenderers.ForEach(x => x.enabled = false);
        }

        private void UpdateRemainingText()
        {
            if (_tunnelInstance != null && _modelModifier != null)
            {
                _tunnelInstance.SetRemainingCount(_modelModifier.BacklogCount / 2);
            }
        }

        private void HandleMoverPushedOut(int index, Mover mover)
        {
            UpdateRemainingText();

            if (_view == null || _spawner == null || _tunnelInstance == null) return;

            Transform slot = _view.GetSlot(index);
            if (slot == null) return;

            Transform startPivot = _tunnelInstance.StartPivot;
            Vector3 startPos = startPivot != null ? startPivot.position : slot.position;
            Quaternion startRot = startPivot != null ? startPivot.rotation : slot.rotation;

            var go = _spawner.Spawn(_view.MoverViewPrefab.gameObject, startPos, startRot, slot);
            var moverView = go.GetComponent<MoverView>();
            if (moverView != null)
            {
                moverView.Bind(mover, _view.Registry);
                _view.SetMoverView(index, moverView);
                moverView.transform.DOMove(slot.position, 0.4f).SetEase(Ease.OutQuad)
                    .SetDelay(0.1f * index);
                moverView.SetLayerRecursively(moverView.transform.parent.gameObject.layer);
            }
            
        }

        public void Unbind()
        {
            if (_modelModifier != null)
            {
                _modelModifier.OnMoverPushedOut -= HandleMoverPushedOut;
                _modelModifier = null;
            }

            if (_spawner != null && _tunnelInstance != null)
            {
                _spawner.Return(_tunnelInstance.gameObject);
            }
            
            _tunnelPrefab = null;
            _tunnelInstance = null;

            if (_view != null)
            {
                _view.HolderRenderers.ForEach(x => x.enabled = true);
                _view = null;
            }
        }
    }
}