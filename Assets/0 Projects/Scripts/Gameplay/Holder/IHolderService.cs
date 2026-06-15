using System.Collections.Generic;
using UnityEngine;

namespace VcGame.Gameplay
{
    public interface IHolderService
    {
        List<Holder> Holders { get; }
        int MaxMoversOnSplines { get; }
        int TotalMoversCount { get; }
        int GetActiveMoversOnSplinesCount();
        List<Mover> GetMoversOnSplines();
        Transform GetHolderPivot(Holder holder);
        HolderView GetHolderView(Holder holder);
    }
}
