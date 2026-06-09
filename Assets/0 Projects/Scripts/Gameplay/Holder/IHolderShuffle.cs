using System;
using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public interface IHolderShuffle
    {
        void Execute(List<Mover> movers, Action onComplete = null);
    }
}