using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.Gameplay
{
    public enum MechanicType
    {
        None = 0,
        Hidden = 1,
        Container = 2,
        GlassRoom = 3,
        SameColor = 4,
        Tunnel = 5,
        Locked = 6,
        Frozen = 7,
        Screw = 8,
        Star = 9,
        LongMover = 10,
        Garage = 11,
        Camouflage = 12,
        Chained = 13,
    }

    [Serializable]
    public class MechanicEntry
    {
        public int mechanicType;
        public string mechanicData;
    }

    public static class ModifierFactory
    {
        // Backward compatible: accepts a JSON array of MechanicEntry (new) or a single MechanicEntry object (legacy).
        public static List<MechanicEntry> ParseMechanics(string metaData)
        {
            if (string.IsNullOrWhiteSpace(metaData)) return null;

            string trimmed = metaData.TrimStart();

            if (trimmed.StartsWith("["))
            {
                return JsonConvert.DeserializeObject<List<MechanicEntry>>(metaData);
            }

            var single = JsonConvert.DeserializeObject<MechanicEntry>(metaData);
            return single != null ? new List<MechanicEntry> { single } : null;
        }

        public static void AttachMoverModifiers(Mover mover)
        {
            if (mover?.Data == null) return;

            try
            {
                var mechanics = ParseMechanics(mover.Data.metaData);
                if (mechanics == null) return;

                foreach (var entry in mechanics)
                {
                    var moverModifier = CreateMoverModifier(entry);
                    if (moverModifier != null)
                    {
                        mover.AddModifier(moverModifier);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ModifierFactory] Failed to deserialize Mover metaData: {ex}");
            }
        }

        public static void AttachHolderModifiers(Holder holder)
        {
            if (holder?.Data == null) return;

            try
            {
                var mechanics = ParseMechanics(holder.Data.metaData);
                if (mechanics == null) return;

                foreach (var entry in mechanics)
                {
                    var holderModifier = CreateHolderModifier(entry);
                    if (holderModifier != null)
                    {
                        holder.AddModifier(holderModifier);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ModifierFactory] Failed to deserialize Holder metaData: {ex}");
            }
        }

        // public: camo lột ra một mechanic mới giữa màn và phải dựng nó qua đúng đường này —
        // nhiều modifier có [Inject] nên không được new tay.
        public static IMoverModifier CreateMoverModifier(MechanicEntry entry)
        {
            return (MechanicType)entry.mechanicType switch
            {
                MechanicType.Hidden => new HiddenMoverModifier(),
                MechanicType.Frozen => new FrozenMoverModifier(entry.mechanicData),
                MechanicType.Locked => new LockMoverModifier(entry.mechanicData),
                MechanicType.Screw => new ScrewMoverModifier(),
                MechanicType.Star => new StarMoverModifier(),
                MechanicType.LongMover => new LongMoverModifier(entry.mechanicData),
                MechanicType.Camouflage => new CamouflageMoverModifier(),
                MechanicType.Chained => new ChainedMoverModifier(entry.mechanicData),
                _ => null
            };
        }

        private static IHolderModifier CreateHolderModifier(MechanicEntry entry)
        {
            return (MechanicType)entry.mechanicType switch
            {
                MechanicType.Container => new ContainerHolderModifier(entry.mechanicData),
                MechanicType.GlassRoom => new GlassRoomHolderModifier(entry.mechanicData),
                MechanicType.SameColor => new SameColorHolderModifier(entry.mechanicData),
                MechanicType.Tunnel => new TunnelHolderModifier(),
                MechanicType.Locked => new LockHolderModifier(entry.mechanicData),
                MechanicType.Star => new StarHolderModifier(),
                MechanicType.Garage => new GarageHolderModifier(entry.mechanicData),
                _ => null
            };
        }
    }
}