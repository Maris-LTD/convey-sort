using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public interface IGameplayRegistry
    {
        void RegisterMover(Mover model, MoverView view);
        void UnregisterMover(Mover model);
        MoverView GetMoverView(Mover model);
        
        void RegisterMovement(MoverMovement movement);
        void UnregisterMovement(MoverMovement movement);
        MoverMovement GetMoverMovementBySlot(Transform slotPoint);
        
        List<MoverView> GetAllMoverViews();
        void Clear();
    }
}
