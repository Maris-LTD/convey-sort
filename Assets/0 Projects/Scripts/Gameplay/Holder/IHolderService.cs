using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public interface IHolderService
    {
        IReadOnlyList<Holder> Holders { get; }
        int MaxMoversOnSplines { get; }
        int TotalMoversCount { get; }
        int GetActiveMoversOnSplinesCount();
        List<Mover> GetMoversOnSplines();
        bool RemoveMoversOnSplinesByColor(int colorId);
        Transform GetHolderPivot(Holder holder);
        HolderView GetHolderView(Holder holder);
        int ContinueCount { get; }
        void ApplyContinue();
        int GetReleasingHoldersCount();
    }
}
