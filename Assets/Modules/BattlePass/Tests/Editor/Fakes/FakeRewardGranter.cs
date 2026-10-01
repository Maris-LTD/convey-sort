using System;
using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.BattlePass.Tests
{
    public sealed class FakeRewardGranter : IRewardGranter
    {
        public readonly List<List<RewardData>> Grants = new();
        public readonly List<string> Sources = new();

        public Action OnGrant { get; set; }

        public void GrantAll(IEnumerable<RewardData> rewards, string source, bool addToCache = false)
        {
            OnGrant?.Invoke();
            Grants.Add(new List<RewardData>(rewards));
            Sources.Add(source);
        }
    }
}
