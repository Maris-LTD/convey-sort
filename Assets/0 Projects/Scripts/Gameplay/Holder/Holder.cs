using System;
using System.Collections.Generic;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class Holder
    {
        public HolderData Data { get; private set; }

        private readonly List<Mover> _movers = new();

        public List<Mover> Movers => _movers;

        public event Action<int, float> OnMoverReleased;

        public Holder(HolderData data)
        {
            Data = data;
            foreach (var moverData in data.movers)
            {
                var mover = GetMoverInstance(moverData);
                _movers.Add(mover);
                //Slot trong co gia tri la null
                if (mover == null) continue;

                mover.LinkedTrack = data.linkedTrack;

                mover.OnMoverClicked += OnMoverClicked;
            }
        }

        public void Dispose()
        {
            foreach (var mover in _movers)
            {
                if (mover != null)
                {
                    mover.OnMoverClicked -= OnMoverClicked;
                }
            }
            
            _movers.Clear();
        }

        public void StartLevel()
        {
            UpdateClickableMovers();
        }

        private void UpdateClickableMovers()
        {
            // First, disable interaction on all movers in the holder.
            foreach (var mover in _movers)
            {
                if (mover != null)
                {
                    mover.SetClickable(false);
                }
            }

            // Then, enable interaction on the head of each lane (Lane 0: even, Lane 1: odd).
            int head0 = FindHeadIndex(0);
            if (head0 >= 0 && head0 < _movers.Count)
            {
                _movers[head0].SetClickable(true);
            }

            int head1 = FindHeadIndex(1);
            if (head1 >= 0 && head1 < _movers.Count)
            {
                _movers[head1].SetClickable(true);
            }
        }

        private int FindHeadIndex(int lane)
        {
            for (int i = lane; i < _movers.Count; i += 2)
            {
                if (_movers[i] != null)
                {
                    return i;
                }
            }
            return -1;
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            if (moverData == null)
            {
                return null;
            }
            return new Mover(moverData);
        }

        private void OnMoverClicked(Mover mover)
        {
            int clickedIndex = _movers.IndexOf(mover);
            if (clickedIndex < 0) return;

            int colorId = mover.Data.colorId;

            List<int> indicesToRelease = new List<int>();

            for (int i = 0; i < _movers.Count;i ++)
            {
                var m = _movers[i];
                if (m == null)
                {
                    continue;
                }
                if (m.Data.colorId == colorId)
                {
                    indicesToRelease.Add(i);
                }
                else
                {
                    break;
                }
            }

            // Release matching movers with staggered delays
            float delay = 0f;
            float staggerTime = 0.25f;

            foreach (var index in indicesToRelease)
            {
                var m = _movers[index];
                if (m != null)
                {
                    m.SetClickable(false);
                    m.OnMoverClicked -= OnMoverClicked;
                    _movers[index] = null;

                    OnMoverReleased?.Invoke(index, delay);
                    delay += staggerTime;
                }
            }

            // Recalculate clickability for remaining movers
            UpdateClickableMovers();
        }
    }
}