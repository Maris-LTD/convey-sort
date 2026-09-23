using System.Collections.Generic;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using MNV.RewardFly;
using UnityEngine;

namespace BallSort
{
    public class RewardFlyAdapter : IRewardFly
    {
        private readonly Dictionary<string, List<IRewardFlyTarget>> _targets = new();

        public void Fly(RewardFlyOrder order)
        {
            IRewardFlyTarget target = FindTarget(order.TargetId);
            if (GameServices.RewardFly == null || target == null)
            {
                order.OnComplete?.Invoke();
                return;
            }

            GameServices.RewardFly.Fly(new RewardFlyRequest
            {
                RewardId = order.RewardId,
                TargetRect = target.Rect,
                TargetArrived = target.NotifyArrived,
                From = order.From,
                Amount = order.Amount,
                PresentFirst = order.PresentFirst,
                PresentHold = order.PresentHold,
                OnComplete = order.OnComplete
            });
        }

        public void RegisterTarget(string targetId, IRewardFlyTarget target)
        {
            if (string.IsNullOrEmpty(targetId) || target == null)
                return;

            if (!_targets.TryGetValue(targetId, out var list))
            {
                list = new List<IRewardFlyTarget>();
                _targets[targetId] = list;
            }

            list.Remove(target);
            list.Add(target);
        }

        public void UnregisterTarget(string targetId, IRewardFlyTarget target)
        {
            if (!string.IsNullOrEmpty(targetId) && _targets.TryGetValue(targetId, out var list))
                list.Remove(target);
        }

        private IRewardFlyTarget FindTarget(string targetId)
        {
            if (string.IsNullOrEmpty(targetId) || !_targets.TryGetValue(targetId, out var list))
                return null;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] is not Component component || component == null)
                {
                    list.RemoveAt(i);
                    continue;
                }

                if (component.gameObject.activeInHierarchy)
                    return list[i];
            }

            return null;
        }
    }
}
