using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardFlyService : IRewardFlyService
    {
        private readonly RewardCatalog _catalog;
        private readonly RewardFlyAnimator _animator;
        private readonly IRewardTargetRegistry _targets;
        private readonly RectTransform _centerFallback;

        public RewardFlyService(
            RewardCatalog catalog,
            RewardFlyAnimator animator,
            IRewardTargetRegistry targets,
            RectTransform centerFallback)
        {
            _catalog = catalog;
            _animator = animator;
            _targets = targets;
            _centerFallback = centerFallback;
        }

        public void Fly(RewardFlyRequest request)
        {
            if (request == null)
                return;

            RewardDefinition def = _catalog.Get(request.RewardId);
            if (def == null)
            {
                request.OnComplete?.Invoke();
                return;
            }

            RewardTargetAnchor target = null;
            RectTransform targetRect = request.TargetRect;
            if (targetRect == null)
            {
                if (!_targets.TryGet(request.TargetId, out target))
                {
                    request.OnComplete?.Invoke();
                    return;
                }

                targetRect = target.Rect;
            }

            RewardSpawnPlan plan = RewardSpawnPlanner.Build(request.Amount, def.SpawnMode, def.MaxSpawnCount);
            if (plan.IconCount == 0)
            {
                request.OnComplete?.Invoke();
                return;
            }

            _animator.Preload(def);

            RectTransform from = request.From != null ? request.From : _centerFallback;
            if (!request.FromSnapshot.HasValue && from == null)
            {
                request.OnComplete?.Invoke();
                return;
            }

            RewardFlySource snapshot = request.FromSnapshot;

            Vector2 startPos;
            if (!snapshot.HasValue)
                startPos = _animator.ToLocal(from);
            else
                startPos = snapshot.IsLocal ? snapshot.Point : _animator.ScreenToLocal(snapshot.Point);

            if (snapshot.ZeroLocalX)
                startPos.x = 0f;

            Vector2 startSize = snapshot.Size != Vector2.zero
                ? snapshot.Size
                : (from != null ? from.rect.size : Vector2.zero);

            float hold = request.PresentFirst ? request.PresentHold : 0f;
            string rewardId = request.RewardId;

            _animator.Fly(
                def,
                startPos,
                startSize,
                targetRect,
                plan,
                hold,
                Mathf.Max(0f, request.StartDelay),
                request.IconOverride,
                request.AmountText,
                request.StartAtSourceSize,
                amount =>
                {
                    request.OnItemArrived?.Invoke(amount);
                    if (target != null)
                        target.NotifyArrived(rewardId);
                    else
                        request.TargetArrived?.Invoke();
                },
                () =>
                {
                    if (target != null)
                        target.NotifyAllArrived(rewardId);
                    request.OnComplete?.Invoke();
                });
        }
    }
}
