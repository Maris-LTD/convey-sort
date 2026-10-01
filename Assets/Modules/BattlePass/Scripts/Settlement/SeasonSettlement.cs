using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class SeasonSettlement
    {
        private readonly BattlePassLifecycle _lifecycle;
        private readonly BattlePassSaveRepository _repository;
        private readonly IRewardGranter _granter;

        public SeasonSettlement(BattlePassLifecycle lifecycle, BattlePassSaveRepository repository,
            IRewardGranter granter)
        {
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _granter = granter ?? throw new ArgumentNullException(nameof(granter));
        }

        public SeasonSettlementResult Compute(BattlePassSaveData save, BattlePassConfig config)
        {
            if (!_lifecycle.IsEnded(save))
                return SeasonSettlementResult.None;

            List<RewardData> unclaimed = RewardMerger.Merge(StageClaims.CollectClaimable(save, config));
            int bankKeys = save.premium ? save.bankKeys : 0;
            return new SeasonSettlementResult(save.seasonId, unclaimed, bankKeys, config.CoinBank.CoinsFor(bankKeys));
        }

        public SeasonSettlementResult Commit(BattlePassSaveData save, BattlePassConfig config,
            bool addToCache = false)
        {
            SeasonSettlementResult result = Compute(save, config);
            if (!result.HasSeason)
                return result;

            StageClaims.ClaimAll(save, config);
            save.bankKeys = 0;
            save.settledSeasonId = save.seasonId;
            _repository.Save(save);

            List<RewardData> grant = result.CollectGrant();
            if (grant.Count > 0)
                _granter.GrantAll(grant, BattlePassIds.Source, addToCache);

            return result;
        }
    }
}
