using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassKeyFlyStep : IHomeEntryStep
    {
        private const float PresentHold = 0.3f;

        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly IRewardFly _rewardFly;

        private RectTransform _source;
        private BattlePassRingProgress _progressView;

        public void SetSource(RectTransform source) => _source = source;

        public void SetProgressView(BattlePassRingProgress progressView) => _progressView = progressView;

        public void ClearProgressView(BattlePassRingProgress progressView)
        {
            if (_progressView == progressView)
                _progressView = null;
        }

        public void ClearSource(RectTransform source)
        {
            if (_source == source)
                _source = null;
        }

        public IEnumerator Run()
        {
            if (_service == null)
                yield break;

            int pending = _service.PendingKeys;
            if (pending <= 0 || _rewardFly == null || !_service.IsActive)
            {
                _service.ConsumePendingKeys();
                yield break;
            }

            bool arrived = false;
            _rewardFly.Fly(new RewardFlyOrder
            {
                RewardId = BattlePassIds.KeyReward,
                TargetId = BattlePassIds.KeyTarget,
                From = _source,
                Amount = pending,
                PresentFirst = true,
                PresentHold = PresentHold,
                OnComplete = () => arrived = true
            });

            yield return new WaitUntil(() => arrived);
            _service.ConsumePendingKeys();
            yield return new WaitWhile(() => _progressView != null && _progressView.IsAnimating);
        }

        public void Abort()
        {
            _service?.ConsumePendingKeys();
        }
    }
}
