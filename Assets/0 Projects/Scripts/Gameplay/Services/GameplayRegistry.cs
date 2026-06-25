using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GameplayRegistry : IGameplayRegistry
    {
        private readonly Dictionary<Mover, MoverView> _moverViews = new();
        private readonly List<MoverMovement> _moverMovements = new();

        public void RegisterMover(Mover model, MoverView view)
        {
            if (model == null) return;
            _moverViews[model] = view;
        }

        public void UnregisterMover(Mover model)
        {
            if (model == null) return;
            _moverViews.Remove(model);
        }

        public MoverView GetMoverView(Mover model)
        {
            if (model == null) return null;
            _moverViews.TryGetValue(model, out var view);
            return view;
        }

        public void RegisterMovement(MoverMovement movement)
        {
            if (movement == null) return;
            if (!_moverMovements.Contains(movement))
            {
                _moverMovements.Add(movement);
            }
        }

        public void UnregisterMovement(MoverMovement movement)
        {
            if (movement == null) return;
            _moverMovements.Remove(movement);
        }

        public MoverMovement GetMoverMovementBySlot(Transform slotPoint)
        {
            if (slotPoint == null) return null;
            foreach (var movement in _moverMovements)
            {
                if (movement != null && movement.TargetObject == slotPoint)
                {
                    return movement;
                }
            }
            return null;
        }

        public List<MoverView> GetAllMoverViews()
        {
            return new List<MoverView>(_moverViews.Values);
        }

        public void Clear()
        {
            _moverViews.Clear();
            _moverMovements.Clear();
        }
    }
}
