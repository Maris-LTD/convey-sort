using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Reflection-discovered list of every <see cref="IMapValidator"/> with a parameterless constructor.
    /// Adding a validator class is enough to register it; deleting it removes it.
    /// </summary>
    public static class MapValidatorRegistry
    {
        private static List<IMapValidator> _validators;

        public static IReadOnlyList<IMapValidator> GetAll() => _validators ??= Build();

        private static List<IMapValidator> Build()
        {
            var result = new List<IMapValidator>();
            var baseType = typeof(IMapValidator);

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try { types = asm.GetTypes(); }
                catch { continue; }

                foreach (var t in types)
                {
                    if (t.IsAbstract || t.IsInterface || !baseType.IsAssignableFrom(t)) continue;
                    if (t.GetConstructor(Type.EmptyTypes) == null) continue;

                    try { result.Add((IMapValidator)Activator.CreateInstance(t)); }
                    catch (Exception ex) { Debug.LogError($"[MapValidatorRegistry] Could not create {t.Name}: {ex.Message}"); }
                }
            }

            return result;
        }
    }
}
