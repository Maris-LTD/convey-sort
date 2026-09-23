using System.Collections.Generic;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class PageInputGate : MonoBehaviour, IPageInputGate
    {
        [SerializeField] private GameObject blockRaycast;
        [SerializeField] private List<Button> blockedButtons = new();
        [SerializeField] private List<Transform> blockedButtonRoots = new();
        [SerializeField] private bool blockPageSwipe = true;

        public virtual void SetBlocked(bool blocked)
        {
            if (blockRaycast != null)
                blockRaycast.SetActive(blocked);

            for (int i = 0; i < blockedButtons.Count; i++)
            {
                if (blockedButtons[i] != null)
                    blockedButtons[i].interactable = !blocked;
            }

            for (int i = 0; i < blockedButtonRoots.Count; i++)
            {
                if (blockedButtonRoots[i] == null)
                    continue;

                foreach (Button button in blockedButtonRoots[i].GetComponentsInChildren<Button>(true))
                    button.interactable = !blocked;
            }

            // blockRaycast nằm trong canvas của chính page nên PageSwipeInput không coi là
            // overlay → không chặn được swipe. Phải khoá gate riêng.
            if (blocked && blockPageSwipe)
                PageSwipeGate.Block(this);
            else
                PageSwipeGate.Unblock(this);
        }

        private void OnDisable()
        {
            SetBlocked(false);
        }

        // Gate là static: scene bị đổi lúc đang block thì phải nhả, không thì swipe chết luôn.
        private void OnDestroy()
        {
            PageSwipeGate.Unblock(this);
        }
    }
}
