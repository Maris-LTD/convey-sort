using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    

    [Serializable]
    public class GlassConveyorData
    {
        public float startDistance;
        public float endDistance;
        public int requiredCompletions = 1;

        public int nodeCount;
        public float widthScale = 1f;
        public float depthOffset;
        public float lateralOffset;
    }
    
    public class GlassConveyorBlockModifier : IHolderModifier
    {
        private readonly GlassConveyorGate _gate;

        public GlassConveyorBlockModifier(GlassConveyorGate gate)
        {
            _gate = gate;
        }

        private bool IsOpen => _gate == null || _gate.IsOpen;

        public void Initialize(Holder holder)
        {
        }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive) => IsOpen && currentCanReceive;

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick) => IsOpen && currentCanClick;

        public bool ModifyIsCompleted(bool currentIsCompleted) => IsOpen && currentIsCompleted;

        public bool ModifyCanShuffle(bool currentCanShuffle) => IsOpen && currentCanShuffle;

        public string GetHolderLayer(string currentLayer) => IsOpen ? currentLayer : "InHolderLock";

        public void OnMoverReleased(int index)
        {
        }

        public void OnMoverReceived(int index, Mover mover)
        {
        }

        public void Dispose()
        {
        }

        public bool OverrideInitialMovers(List<GameData.MoverData> rawMovers, List<Mover> targetMovers,
            System.Func<GameData.MoverData, Mover> instantiator) => false;
    }
}
