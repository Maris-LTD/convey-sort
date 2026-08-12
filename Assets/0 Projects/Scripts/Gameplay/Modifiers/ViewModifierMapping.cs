using System;
using System.Collections.Generic;

namespace BallSort.Gameplay.Modifiers
{
    public static class ViewModifierMapping
    {
        private static readonly Dictionary<Type, Type> Mapping = new();
        private static bool _initialized;
        private const string Prefix = "BallSort.Gameplay.";

        private static void Initialize()
        {
            if (_initialized) return;

            // Register mappings. If class names do not exist in the assembly yet,
            // they will be ignored gracefully without compile errors.
            RegisterMapping(Prefix + nameof(HiddenMoverModifier), Prefix + nameof(HiddenMoverView));
            RegisterMapping(Prefix + nameof(ContainerHolderModifier), Prefix + nameof(ContainerViewHolderModifier));
            RegisterMapping(Prefix + nameof(GlassRoomHolderModifier), Prefix + nameof(GlassRoomViewHolderModifier));
            RegisterMapping(Prefix + nameof(SameColorHolderModifier), Prefix + nameof(SameColorViewHolderModifier));
            RegisterMapping(Prefix + nameof(TunnelHolderModifier), Prefix + nameof(TunnelViewHolderModifier));
            RegisterMapping(Prefix + nameof(FrozenMoverModifier), Prefix + nameof(FrozenMoverViewModifier));
            RegisterMapping(Prefix + nameof(LockHolderModifier), Prefix + nameof(LockHolderViewModifier));
            RegisterMapping(Prefix + nameof(LockMoverModifier), Prefix + nameof(LockMoverViewModifier));
            RegisterMapping(Prefix + nameof(ScrewMoverModifier), Prefix + nameof(ScrewMoverViewModifier));
            RegisterMapping(Prefix + nameof(StarMoverModifier), Prefix + nameof(StarMoverViewModifier));
            RegisterMapping(Prefix + nameof(StarHolderModifier), Prefix + nameof(StarViewHolderModifier));
            RegisterMapping(Prefix + nameof(LongMoverModifier), Prefix + nameof(LongMoverViewModifier));
            RegisterMapping(Prefix + nameof(GarageHolderModifier), Prefix + nameof(GarageViewHolderModifier));
            RegisterMapping(Prefix + nameof(CamouflageMoverModifier), Prefix + nameof(CamouflageMoverViewModifier));
            RegisterMapping(Prefix + nameof(ChainedMoverModifier), Prefix + nameof(ChainedMoverViewModifier));
            _initialized = true;
        }

        private static void RegisterMapping(string modelTypeName, string viewTypeName)
        {
            Type modelType = Type.GetType(modelTypeName) ?? Type.GetType(modelTypeName + ", Assembly-CSharp");
            Type viewType = Type.GetType(viewTypeName) ?? Type.GetType(viewTypeName + ", Assembly-CSharp");

            if (modelType != null && viewType != null)
            {
                Mapping[modelType] = viewType;
            }
        }

        public static Type GetViewModifierType(Type modelModifierType)
        {
            Initialize();
            Mapping.TryGetValue(modelModifierType, out var viewType);
            return viewType;
        }
    }
}