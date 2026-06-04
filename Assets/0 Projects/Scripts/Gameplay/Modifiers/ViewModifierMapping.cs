using System;
using System.Collections.Generic;

namespace VcGame.Gameplay.Modifiers
{
    public static class ViewModifierMapping
    {
        private static readonly Dictionary<Type, Type> _mapping = new();
        private static bool _initialized = false;

        private static void Initialize()
        {
            if (_initialized) return;

            // Register mappings. If class names do not exist in the assembly yet,
            // they will be ignored gracefully without compile errors.
            RegisterMapping(
                "VcGame.Gameplay.HiddenMoverModifier",
                "VcGame.Gameplay.HiddenMoverView"
            );

            _initialized = true;
        }

        private static void RegisterMapping(string modelTypeName, string viewTypeName)
        {
            Type modelType = Type.GetType(modelTypeName) ?? Type.GetType(modelTypeName + ", Assembly-CSharp");
            Type viewType = Type.GetType(viewTypeName) ?? Type.GetType(viewTypeName + ", Assembly-CSharp");

            if (modelType != null && viewType != null)
            {
                _mapping[modelType] = viewType;
            }
        }

        public static Type GetViewModifierType(Type modelModifierType)
        {
            Initialize();
            _mapping.TryGetValue(modelModifierType, out var viewType);
            return viewType;
        }
    }
}
