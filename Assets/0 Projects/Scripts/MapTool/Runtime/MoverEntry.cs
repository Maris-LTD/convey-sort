using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool
{
    /// <summary>
    /// Authoring data for one mover in a holder's stack: its color and its modifiers.
    /// (Modifiers are polymorphic configs serialized by Odin on the owning <see cref="MapAuthoringContext"/>.)
    /// <see cref="modifier"/> is the primary; <see cref="extraModifiers"/> stacks more on top. The runtime
    /// metaData is a JSON array, so all of them are exported/imported together.
    /// </summary>
    [Serializable]
    public class MoverEntry
    {
        public int colorId;
        public MoverModifierConfig modifier;
        public List<MoverModifierConfig> extraModifiers = new();

        public MoverEntry() { }

        public MoverEntry(int colorId)
        {
            this.colorId = colorId;
        }

        // Primary first, then extras (nulls skipped). Order defines the exported metaData order.
        public IEnumerable<MoverModifierConfig> AllModifiers()
        {
            if (modifier != null) yield return modifier;
            if (extraModifiers == null) yield break;
            foreach (var m in extraModifiers)
            {
                if (m != null) yield return m;
            }
        }

        public T FirstModifier<T>() where T : MoverModifierConfig
        {
            foreach (var m in AllModifiers())
            {
                if (m is T typed) return typed;
            }
            return null;
        }

        // Stamps a modifier, replacing any existing one of the same MechanicType (so a type never doubles up).
        public void AddOrReplaceModifier(MoverModifierConfig config)
        {
            if (config == null) return;
            if (modifier != null && modifier.Type == config.Type) { modifier = config; return; }

            extraModifiers ??= new List<MoverModifierConfig>();
            for (int i = 0; i < extraModifiers.Count; i++)
            {
                if (extraModifiers[i] != null && extraModifiers[i].Type == config.Type)
                {
                    extraModifiers[i] = config;
                    return;
                }
            }

            if (modifier == null) modifier = config;
            else extraModifiers.Add(config);
        }

        // Gỡ đúng một mechanic, giữ nguyên phần còn lại (khác ClearModifiers là xoá sạch). Nếu primary bị
        // gỡ thì extra đầu tiên lên thay, để "primary null nhưng extra còn" không bao giờ xảy ra.
        public bool RemoveModifier(MechanicType type)
        {
            bool removed = false;

            if (modifier != null && modifier.Type == type)
            {
                modifier = null;
                removed = true;
            }

            if (extraModifiers != null)
            {
                int before = extraModifiers.Count;
                extraModifiers.RemoveAll(m => m != null && m.Type == type);
                removed |= extraModifiers.Count != before;
            }

            if (modifier == null && extraModifiers is { Count: > 0 })
            {
                modifier = extraModifiers[0];
                extraModifiers.RemoveAt(0);
            }

            return removed;
        }

        public void ClearModifiers()
        {
            modifier = null;
            extraModifiers?.Clear();
        }
    }
}
