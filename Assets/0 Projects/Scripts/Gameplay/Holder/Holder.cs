using System.Collections.Generic;
using UnityEngine;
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
                
                var mover = GetMoverInstance(moverData);
                _movers.Add(mover);
                //Slot trong co gia tri la null
                if (mover == null) continue;
                
                mover.OnMoverClicked +=  OnMoverClicked;
            }
        }

        public void Dispose()
        {
            foreach (var mover in _movers)
            {
                mover.OnMoverClicked -= OnMoverClicked;
            }
            
            _movers.Clear();
        }

        public void StartLevel()
        {
            var first = _movers.FindIndex(x => x != null);
            if (first >= 0 && first < _movers.Count)
            {
                _movers[first].OpenToClick();
                _movers[first + 1].OpenToClick();
            }
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            return new Mover(moverData);
        }

        private void OnMoverClicked(Mover mover)
        {
            
        }
    }
}