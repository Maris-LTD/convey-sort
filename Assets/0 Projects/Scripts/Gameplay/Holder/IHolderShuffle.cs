using System;
using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public interface IHolderShuffle
    {
        void Execute(List<Mover> movers, int columns, Action onComplete = null);
    }
}