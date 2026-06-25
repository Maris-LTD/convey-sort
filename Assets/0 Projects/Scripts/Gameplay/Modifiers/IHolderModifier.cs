using System;

namespace BallSort.Gameplay
{
    public interface IHolderModifier
    {
        void Initialize(Holder holder);
        
        // Hooks to alter dynamic states
        bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive);
        bool ModifyIsCompleted(bool currentIsCompleted);
        bool ModifyCanShuffle(bool currentCanShuffle);
        string GetHolderLayer(string currentLayer);

        // Hooks to listen to lifecycle events
        void OnMoverReleased(int index);
        void OnMoverReceived(int index, Mover mover);
        
        void Dispose();

        bool OverrideInitialMovers(System.Collections.Generic.List<GameData.MoverData> rawMovers, System.Collections.Generic.List<Mover> targetMovers, System.Func<GameData.MoverData, Mover> instantiator);

        // Hooks to alter interaction state
        bool ModifyCanClickMover(Mover mover, bool currentCanClick);
    }
}