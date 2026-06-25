using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay;
using UnityEngine;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>
    /// Reflection-built map of <see cref="MechanicType"/> -> concrete config type, used to reconstruct the
    /// right config when loading a level. Discovering subclasses automatically means a new modifier config
    /// is picked up with no registration step.
    /// </summary>
    public static class ModifierConfigRegistry
    {
        private static Dictionary<MechanicType, Type> _holder;
        private static Dictionary<MechanicType, Type> _mover;

        public static HolderModifierConfig CreateHolder(MechanicType type)
            => Create<HolderModifierConfig>(EnsureHolder(), type);

        public static MoverModifierConfig CreateMover(MechanicType type)
            => Create<MoverModifierConfig>(EnsureMover(), type);

        private static T Create<T>(Dictionary<MechanicType, Type> map, MechanicType type) where T : ModifierConfig
        {
            return map.TryGetValue(type, out var t) ? (T)Activator.CreateInstance(t) : null;
        }

        private static Dictionary<MechanicType, Type> EnsureHolder()
            => _holder ??= Build<HolderModifierConfig>();

        private static Dictionary<MechanicType, Type> EnsureMover()
            => _mover ??= Build<MoverModifierConfig>();

        private static Dictionary<MechanicType, Type> Build<TBase>() where TBase : ModifierConfig
        {
            var map = new Dictionary<MechanicType, Type>();
            var baseType = typeof(TBase);

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try { types = asm.GetTypes(); }
                catch { continue; }

                foreach (var t in types)
                {
                    if (t.IsAbstract || !baseType.IsAssignableFrom(t)) continue;
                    try
                    {
                        var instance = (ModifierConfig)Activator.CreateInstance(t);
                        if (!map.TryAdd(instance.Type, t))
                        {
                            Debug.LogWarning($"[ModifierConfigRegistry] Duplicate {baseType.Name} for {instance.Type}: " +
                                             $"{t.Name} vs {map[instance.Type].Name}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"[ModifierConfigRegistry] Could not instantiate {t.Name}: {ex.Message}");
                    }
                }
            }

            return map;
        }
    }
}
