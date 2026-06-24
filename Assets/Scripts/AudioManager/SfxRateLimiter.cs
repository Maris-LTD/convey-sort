using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public class SfxRateLimiter
    {
        private readonly Dictionary<SfxId, float> lastPlay =
            new();

        private readonly Dictionary<SfxId, float> cooldown =
            new();

        public void Register(
            SfxId id,
            float cooldownSeconds)
        {
            cooldown[id] = cooldownSeconds;
        }

        public bool CanPlay(SfxId id)
        {
            if (!cooldown.TryGetValue(id, out var cd))
                return true;

            if (!lastPlay.TryGetValue(id, out var last))
            {
                lastPlay[id] = Time.unscaledTime;
                return true;
            }

            if (Time.unscaledTime - last < cd)
                return false;

            lastPlay[id] = Time.unscaledTime;

            return true;
        }
    }
}