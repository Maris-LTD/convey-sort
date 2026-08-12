using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.Gameplay
{
    public interface IGlassConveyorService
    {

        void LoadLevel(List<GlassConveyorData> conveyors);

        void Clear();
    }
}
