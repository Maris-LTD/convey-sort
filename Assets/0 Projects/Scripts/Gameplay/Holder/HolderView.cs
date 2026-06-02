using System.Collections.Generic;
using UnityEngine;
using VCGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public class HolderView : MonoBehaviour
    {
        [SerializeField] private MoverView moverViewPrefab;
        [SerializeField] private List<Transform> slots;

        private ISpawner _spawner;
        private readonly List<MoverView> _movers = new ();
        private Holder _holder;
        private MoverContainer _moverContainer;

        private void Awake()
        {
            _moverContainer = GetComponentInChildren<MoverContainer>();
        }

        public Transform GetSlot(int i)
        {
            return slots[i];
        }

        public MoverView GetMoverView(int i)
        {
            return _movers[i];
        }

        public void Bind(Holder holder)
        {
            _holder = holder;
            _holder.OnMoverReleased += HandleMoverReleased;
            _holder.OnMoverReceived += HandleMoverReceived;

            var posData = holder.Data.position;
            transform.position = new Vector3(posData.x, posData.y, posData.z);
            transform.rotation = Quaternion.Euler(0, 0, holder.Data.rotation);

            for (int i = 0; i < holder.Movers.Count; i++)
            {
                var mover = holder.Movers[i];
                if (mover == null)
                {
                    _movers.Add(null);
                    continue;
                }

                var moverView = GetMoverViewInstance(i);
                moverView.Bind(mover);
                _movers.Add(moverView);
            }
        }

        private void HandleMoverReleased(int index, float delay)
        {
            if (index >= 0 && index < _movers.Count)
            {
                var moverView = _movers[index];
                if (moverView != null)
                {
                    if (_moverContainer != null)
                    {
                        _moverContainer.ReleaseMover(index, moverView, delay);
                    }
                    else
                    {
                        moverView.movement.StartMoving();
                    }
                    _movers[index] = null;
                }
            }
        }

        private void HandleMoverReceived(int index, Mover mover)
        {
            var moverView = FindMoverView(mover);
            if (moverView != null)
            {
                if (index >= 0 && index < _movers.Count)
                {
                    _movers[index] = moverView;
                    moverView.transform.SetParent(GetSlot(index));
                    if (_moverContainer != null)
                    {
                        _moverContainer.ReceiveMover(index, moverView);
                    }
                    else
                    {
                        moverView.movement.StopMoving();
                    }
                }
            }
        }

        private MoverView FindMoverView(Mover mover)
        {
            var allViews = FindObjectsByType<MoverView>(FindObjectsSortMode.None);
            foreach (var view in allViews)
            {
                if (view.Mover == mover)
                {
                    return view;
                }
            }
            return null;
        }

        private void OnDestroy()
        {
            if (_holder != null)
            {
                _holder.OnMoverReleased -= HandleMoverReleased;
                _holder.OnMoverReceived -= HandleMoverReceived;
            }
        }

        private MoverView GetMoverViewInstance(int index)
        {
            Transform slot = GetSlot(index);
            if (_spawner != null)
            {
                var go = _spawner.Spawn(moverViewPrefab.gameObject, slot.position, slot.rotation, slot);
                return go.GetComponent<MoverView>();
            }
            else
            {
                return Instantiate(moverViewPrefab, slot.position, slot.rotation, slot);
            }
        }
        
        #region Logging

        private void OnDrawGizmos()
        {
            int count = 0;
            foreach (Transform child in slots)
            {
                Gizmos.color = Color.red;
                count++;
                Gizmos.DrawSphere(child.position, 0.05f * count);
            }
        }

        #endregion
    }
}