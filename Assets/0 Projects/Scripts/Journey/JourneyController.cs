using System;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    public class JourneyController : SingletonDontDestroy<JourneyController>, IJourneyController, IEjectable
    {
        [SerializeField] private JourneyRewardData _data;
        [SerializeField] private JourneyRewardData _dataLoop;

        public JourneyRewardData RewardData => _data;
        public JourneyRewardData RewardDataLoop => _dataLoop;

        public RewardJourney GetRewardJourney(int index)
        {
            int nonLoopCount = _data.rewards.Length;

            if (index < nonLoopCount)
                return _data.rewards[index];

            // Loop mode: vượt quá level 300 → wrap từ đầu _dataLoop
            if (_dataLoop == null || _dataLoop.rewards.Length == 0)
                return null;

            int loopIndex = (index - nonLoopCount) % _dataLoop.rewards.Length;
            return _dataLoop.rewards[loopIndex];
        }

        public void Register(IScope scope) => scope.Register<IJourneyController>(this);
        public void Unregister(IScope scope) => scope.Unregister<IJourneyController>();
    }
}