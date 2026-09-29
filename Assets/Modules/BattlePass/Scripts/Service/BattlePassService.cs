using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassService
    {
        private readonly BattlePassSession _session;
        private readonly BattlePassLifecycle _lifecycle;
        private readonly SeasonSettlement _settlement;
        private readonly BattlePassPerks _perks;
        private readonly BattlePassProductRouter _router;
        private readonly IRewardGranter _granter;
        private readonly IIapStore _store;
        private readonly Func<int> _playerLevel;
        private int _levelDifficulty = -1;
        private int _claimableBeforePending;
        private float _stageProgressBeforePending;

        public BattlePassService(BattlePassSession session, BattlePassLifecycle lifecycle,
            SeasonSettlement settlement, BattlePassPerks perks, BattlePassProductRouter router,
            IRewardGranter granter, IIapStore store, Func<int> playerLevel)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
            _settlement = settlement ?? throw new ArgumentNullException(nameof(settlement));
            _perks = perks ?? throw new ArgumentNullException(nameof(perks));
            _router = router ?? throw new ArgumentNullException(nameof(router));
            _granter = granter ?? throw new ArgumentNullException(nameof(granter));
            _store = store;
            _playerLevel = playerLevel ?? throw new ArgumentNullException(nameof(playerLevel));
        }

        public event Action Changed
        {
            add => _session.Changed += value;
            remove => _session.Changed -= value;
        }

        private BattlePassSaveData Save => _session.Save;
        private BattlePassConfig Config => _session.Config;

        public BattlePassState State => _lifecycle.GetState(Save, Config, _playerLevel());

        public bool IsActive => _lifecycle.IsActive(Save);

        public bool IsPremium => IsActive && Save.premium;

        public TimeSpan Remaining => _lifecycle.Calendar.Remaining;

        public int StageCount => Config.StageCount;

        public int ClaimableCount => IsActive ? StageClaims.ClaimableCount(Save, Config) : 0;

        public BattlePassSnapshot Snapshot => BattlePassSnapshot.Create(State, Save, Config, Remaining);

        public int KeysFor(int difficulty) => Config.KeysFor(difficulty);

        public int KeysForWin(int difficulty) => IsActive ? KeysFor(difficulty) : 0;

        public int KeysAtRisk => KeysForWin(_levelDifficulty);

        public int PendingKeys { get; private set; }

        public int DisplayedClaimableCount =>
            PendingKeys > 0 ? Math.Min(_claimableBeforePending, ClaimableCount) : ClaimableCount;

        public float StageProgress
        {
            get
            {
                int needed = KeyProgression.KeysNeeded(Save, Config);
                if (KeyProgression.IsCompleted(Save, Config) || needed <= 0)
                    return 1f;
                return Math.Min(1f, (float)KeyProgression.KeysInStage(Save, Config) / needed);
            }
        }

        public float DisplayedStageProgress => PendingKeys > 0 ? _stageProgressBeforePending : StageProgress;

        public void ConsumePendingKeys()
        {
            if (PendingKeys <= 0)
                return;

            PendingKeys = 0;
            _session.NotifyChanged();
        }

        public void OnLevelStarted(int difficulty) => _levelDifficulty = difficulty;

        public StageState GetStageState(int stage, BattlePassTrack track) =>
            StageClaims.GetState(Save, Config, stage, track);

        public IReadOnlyList<RewardData> GetRewards(int stage, BattlePassTrack track) =>
            Config.GetRewards(stage, track);

        public bool HasSpecialReward(int stage) => SpecialReward.IsShownAt(Config, stage);

        public StageState SpecialRewardState => SpecialReward.GetState(Save);

        public bool Join()
        {
            if (!_lifecycle.TryJoin(Save, Config, _playerLevel()))
                return false;

            _perks.Sync(Save);
            _session.Commit();
            return true;
        }

        public bool HandleWin(int difficulty)
        {
            int claimableBefore = ClaimableCount;
            float stageProgressBefore = StageProgress;
            if (!_lifecycle.TryAwardWin(Save, Config, difficulty, out _))
                return false;

            if (PendingKeys <= 0)
            {
                _claimableBeforePending = claimableBefore;
                _stageProgressBeforePending = stageProgressBefore;
            }
            PendingKeys += KeysFor(difficulty);
            _session.Commit();
            return true;
        }

        public bool Claim(int stage, BattlePassTrack track, bool addToCache = false)
        {
            if (!IsActive || !StageClaims.TryClaim(Save, Config, stage, track, out IReadOnlyList<RewardData> rewards))
                return false;

            _session.Commit();
            _granter.GrantAll(rewards, BattlePassIds.Source, addToCache);
            return true;
        }

        public bool CanPurchasePremium => _store != null && _router.CanPurchase(BattlePassIds.PremiumProductId);

        public bool TryGetPremiumPrice(out string price)
        {
            price = null;
            return _store != null && _store.TryGetLocalizedPrice(BattlePassIds.PremiumProductId, out price);
        }

        public bool PurchasePremium(PurchaseWhere where, Action onPurchased)
        {
            if (!CanPurchasePremium)
                return false;

            _store.Purchase(BattlePassIds.PremiumProductId, where, onPurchased);
            return true;
        }

        public void ReportPremiumShown(PurchaseWhere where) =>
            _store?.ReportOfferShown(BattlePassIds.PremiumProductId, where);

        public SeasonSettlementResult ComputeSettlement() => _settlement.Compute(Save, Config);

        public SeasonSettlementResult CommitSettlement(bool addToCache = false)
        {
            SeasonSettlementResult result = _settlement.Commit(Save, Config, addToCache);
            if (!result.HasSeason)
                return result;

            _perks.Sync(Save);
            _session.Commit();
            return result;
        }

        public void Refresh(bool refreshPerks = false)
        {
            bool changed = Save.joined && KeyProgression.Reconcile(Save, Config).HasChanges;
            changed |= _perks.Sync(Save, refreshPerks);

            if (changed)
                _session.Commit();
            else
                _session.NotifyChanged();
        }
    }
}
