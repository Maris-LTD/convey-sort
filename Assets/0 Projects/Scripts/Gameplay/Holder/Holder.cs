using System.Collections.Generic;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class Holder
    {
        public HolderData Data { get; private set; }

        private readonly List<Mover> _movers = new();

        public List<Mover> Movers => _movers;

        public Holder(HolderData data)
        {
            Data = data;
            foreach (var moverData in data.movers)
            {
                _movers.Add(GetMoverInstance(moverData));
            }
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            return new Mover(moverData);
        }
    }
}