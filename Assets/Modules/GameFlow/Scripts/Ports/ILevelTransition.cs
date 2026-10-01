using System;

namespace Games.Modules.GameFlow
{
    public interface ILevelTransition
    {
        void Play(int nextLevelIndex, Action onArrived);
    }
}
