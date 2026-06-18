using UnityEngine;
using VcGame.Common.Pooling;
using DG.Tweening;

namespace VcGame.Gameplay
{
    public class TunnelViewHolderModifier : MonoBehaviour, IHolderViewModifier
    {
        private const string TunnelViewPath = "Mechanics/Tunnel";
        private GameObject _tunnelPrefab;
        private TunnelView _tunnelInstance;

        private ISpawner _spawner;
        private HolderView _view;
        private TunnelHolderModifier _modelModifier;
        
        public void Bind(HolderView view, Holder holder, IHolderModifier ownedModifier, ISpawner spawner)
        {
            _view = view;
            _spawner = spawner;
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
                _tunnelInstance.SetRemainingCount(_modelModifier.BacklogCount);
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
                moverView.Bind(mover, _view.BoardService, _view.HolderService, _view.Registry, _spawner);
                _view.SetMoverView(index, moverView);
                UnityEngine.Debug.Log($"[TunnelView] Spawned MoverView for mover colorId={mover.ColorId}, CanClick={mover.CanClick}");

                // Animate the mover view sliding out from the tunnel release pivot to the slot position

                moverView.transform.DOMove(slot.position, 0.4f).SetEase(Ease.OutQuad)
                    .SetDelay(0.1f * index);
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
            _spawner = null;
            
            _view.HolderRenderers.ForEach(x => x.enabled = true);
            _view = null;
        }
    }
}