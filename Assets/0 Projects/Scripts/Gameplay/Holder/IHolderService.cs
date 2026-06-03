using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public interface IHolderService
    {
        List<Holder> Holders { get; }
        int MaxMoversOnSplines { get; }
        int TotalMoversCount { get; }
        int GetActiveMoversOnSplinesCount();
        List<Mover> GetMoversOnSplines();
    }
}
