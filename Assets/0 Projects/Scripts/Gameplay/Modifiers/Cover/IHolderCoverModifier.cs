using System;

namespace BallSort.Gameplay
{
    public interface IHolderCoverModifier
    {
        bool IsUnlocked { get; }
        MoverCoverMode CoverMode { get; }
        event Action<bool> OnUnlocked;
    }
}
