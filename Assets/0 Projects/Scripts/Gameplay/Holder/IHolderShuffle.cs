using System;
using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public interface IHolderShuffle
    {
        void Execute(List<Mover> movers, int columns, Action onComplete = null);
        bool CanExecute(List<Mover> movers, int columns);
    }
}