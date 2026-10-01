using System;
using UnityEngine;

namespace Games.Core.Ui
{
    public interface IModuleUiRegistry
    {
        event Action<string, SlidePage> PageRegistered;

        void Provide(string slotId, GameObject prefab);
        void Withdraw(string slotId, GameObject prefab);
        void Fill(UiSlot slot);

        void RegisterHomeEntryStep(string slotId, IHomeEntryStep step);
        void UnregisterHomeEntryStep(string slotId, IHomeEntryStep step);
        IHomeEntryStep FindHomeEntryStep(string slotId);

        void RegisterPage(string pageId, SlidePage page);
        void UnregisterPage(string pageId, SlidePage page);
        SlidePage FindPage(string pageId);
    }
}
