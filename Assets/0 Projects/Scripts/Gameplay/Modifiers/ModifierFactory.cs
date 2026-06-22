using System;
using UnityEngine;

namespace VcGame.Gameplay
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
    }

    [Serializable]
    public class MoverMechanicData
    {
        public int mechanicType;
        public string mechanicData;
    }

    [Serializable]
    public class HolderMechanicData
    {
        public int mechanicType;
        public string mechanicData;
    }

    public static class ModifierFactory
    {
        public static void AttachMoverModifiers(Mover mover)
        {
            if (mover?.Data == null || string.IsNullOrEmpty(mover.Data.metaData))
            {
                return;
            }

            try
            {
                var mechanicData = JsonUtility.FromJson<MoverMechanicData>(mover.Data.metaData);
                if (mechanicData == null) return;

                IMoverModifier moverModifier = null;

                switch ((MechanicType)mechanicData.mechanicType)
                {
                    case MechanicType.Hidden:
                        moverModifier = new HiddenMoverModifier();
                        break;
                    case MechanicType.Frozen:
                        moverModifier = new FrozenMoverModifier(mechanicData.mechanicData);
                        break;
                    case MechanicType.Locked:
                        moverModifier = new LockMoverModifier(mechanicData.mechanicData);
                        break;
                    case MechanicType.Screw:
                        moverModifier = new ScrewMoverModifier();
                        break;
                }

                if (moverModifier != null)
                {
                    mover.AddModifier(moverModifier);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ModifierFactory] Failed to deserialize Mover metaData: {ex}");
            }
        }

        public static void AttachHolderModifiers(Holder holder)
        {
            if (holder?.Data == null || string.IsNullOrEmpty(holder.Data.metaData))
            {
                return;
            }

            try
            {
                var mechanicData = JsonUtility.FromJson<HolderMechanicData>(holder.Data.metaData);
                if (mechanicData == null) return;

                IHolderModifier holderModifier = null;

                switch ((MechanicType)mechanicData.mechanicType)
                {
                    case MechanicType.Container:
                        holderModifier = new ContainerHolderModifier(mechanicData.mechanicData);
                        break;
                    case MechanicType.GlassRoom:
                        holderModifier = new GlassRoomHolderModifier(mechanicData.mechanicData);
                        break;
                    case MechanicType.SameColor:
                        holderModifier = new SameColorHolderModifier(mechanicData.mechanicData);
                        break;
                    case  MechanicType.Tunnel:
                        holderModifier = new TunnelHolderModifier();
                        break;
                    case MechanicType.Locked:
                        holderModifier = new LockHolderModifier(mechanicData.mechanicData);
                        break;
                }
                
                if (holderModifier != null)
                {
                    holder.AddModifier(holderModifier);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ModifierFactory] Failed to deserialize Holder metaData: {ex}");
            }
        }
    }
}
