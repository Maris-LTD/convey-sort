using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Games.Core.Ui
{
    public class ModuleUiRegistry : IModuleUiRegistry
    {
        private readonly Dictionary<string, List<GameObject>> _prefabs = new();
        private readonly Dictionary<string, List<IHomeEntryStep>> _steps = new();
        private readonly Dictionary<string, List<SlidePage>> _pages = new(StringComparer.OrdinalIgnoreCase);

        public event Action<string, SlidePage> PageRegistered;

        public void Provide(string slotId, GameObject prefab)
        {
            if (string.IsNullOrEmpty(slotId) || prefab == null)
                return;

            List<GameObject> list = ListOf(_prefabs, slotId);
            if (list.Contains(prefab))
                return;

            list.Add(prefab);
            foreach (UiSlot slot in FindFilledSlots(slotId))
                slot.Mount(prefab);
        }

        public void Withdraw(string slotId, GameObject prefab)
        {
            if (string.IsNullOrEmpty(slotId) || !_prefabs.TryGetValue(slotId, out var list) || !list.Remove(prefab))
                return;

            foreach (UiSlot slot in FindFilledSlots(slotId))
                slot.Unmount(prefab);
        }

        public void Fill(UiSlot slot)
        {
            if (slot == null || string.IsNullOrEmpty(slot.SlotId) || !_prefabs.TryGetValue(slot.SlotId, out var list))
                return;

            for (int i = 0; i < list.Count; i++)
                slot.Mount(list[i]);
        }

        public void RegisterHomeEntryStep(string slotId, IHomeEntryStep step)
        {
            if (string.IsNullOrEmpty(slotId) || step == null)
                return;

            List<IHomeEntryStep> list = ListOf(_steps, slotId);
            list.Remove(step);
            list.Add(step);
        }

        public void UnregisterHomeEntryStep(string slotId, IHomeEntryStep step)
        {
            if (!string.IsNullOrEmpty(slotId) && _steps.TryGetValue(slotId, out var list))
                list.Remove(step);
        }

        public IHomeEntryStep FindHomeEntryStep(string slotId)
        {
            if (string.IsNullOrEmpty(slotId) || !_steps.TryGetValue(slotId, out var list))
                return null;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] is Object unityObject && unityObject == null)
                {
                    list.RemoveAt(i);
                    continue;
                }

                return list[i];
            }

            return null;
        }

        public void RegisterPage(string pageId, SlidePage page)
        {
            if (string.IsNullOrEmpty(pageId) || page == null)
                return;

            List<SlidePage> list = ListOf(_pages, pageId);
            list.Remove(page);
            list.Add(page);
            PageRegistered?.Invoke(pageId, page);
        }

        public void UnregisterPage(string pageId, SlidePage page)
        {
            if (!string.IsNullOrEmpty(pageId) && _pages.TryGetValue(pageId, out var list))
                list.Remove(page);
        }

        public SlidePage FindPage(string pageId)
        {
            if (string.IsNullOrEmpty(pageId) || !_pages.TryGetValue(pageId, out var list))
                return null;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                {
                    list.RemoveAt(i);
                    continue;
                }

                return list[i];
            }

            return null;
        }

        private static List<T> ListOf<T>(Dictionary<string, List<T>> map, string key)
        {
            if (!map.TryGetValue(key, out var list))
            {
                list = new List<T>();
                map[key] = list;
            }

            return list;
        }

        private static IEnumerable<UiSlot> FindFilledSlots(string slotId)
        {
            UiSlot[] slots = Object.FindObjectsByType<UiSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].SlotId == slotId && slots[i].IsFilled)
                    yield return slots[i];
            }
        }
    }
}
