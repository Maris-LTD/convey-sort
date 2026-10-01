using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class SfxRateLimiter
    {
        private readonly Dictionary<int, float> lastPlay =
            new();

        private readonly Dictionary<int, float> cooldown =
            new();

        public void Register(
            int id,
            float cooldownSeconds)
        {
            cooldown[id] = cooldownSeconds;
        }

        public bool CanPlay(int id)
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