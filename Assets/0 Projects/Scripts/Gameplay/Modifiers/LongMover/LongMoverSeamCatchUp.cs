using System.Collections.Generic;
using BallSort.Gameplay.Board;
using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay
{
    public static class LongMoverSeamCatchUp
    {
        public const float Duration = 0.25f;
        public const float FollowerEnterLag = 0.06f;

        private static readonly HashSet<int> ActiveGroups = new();

        public static bool IsActive(int groupId) => ActiveGroups.Contains(groupId);

        public static void Clear() => ActiveGroups.Clear();

        public static Tween CreateArcMove(Transform target, IBoardService boardService, Vector3 destination,
            float duration, int groupId)
        {
            if (target == null || boardService == null || duration <= 0f) return null;

            var sampler = new RoadSampler(boardService.GetOrderedTracks());
            if (!sampler.IsValid) return null;

            double total = sampler.TotalLength;
            double from = sampler.Project(target.position);
            double to = sampler.Project(destination);
            bool forward = boardService.IsForward;

            double span = (forward ? to - from : from - to) % total;
            if (span < 0.0) span += total;
            if (span <= 0.0001) return null;

            float z = target.position.z;
            float t = 0f;
            bool crossed = false;

            ActiveGroups.Add(groupId);

            return DOTween.To(() => t, x => t = x, 1f, duration)
                .OnUpdate(() =>
                {
                    double travelled = span * t;
                    double distance = forward ? from + travelled : from - travelled;

                    if (!crossed && (forward ? distance >= total : distance <= 0.0))
                    {
                        crossed = true;
                        ActiveGroups.Remove(groupId);
                    }

                    if (!sampler.TryEvaluate(distance, out Vector3 pos)) return;

                    pos.z = z;
                    target.position = pos;
                })
                .OnComplete(() => ActiveGroups.Remove(groupId))
                .OnKill(() => ActiveGroups.Remove(groupId))
                .SetEase(Ease.Linear);
        }
    }
}
