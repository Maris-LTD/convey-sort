using System;
using System.Collections.Generic;
using Games.Core.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassTrackView : MonoBehaviour
    {
        private static readonly ItemType[] SlotTypes =
        {
            ItemType.Coin, ItemType.Live, ItemType.Booster1, ItemType.Booster2, ItemType.Booster3, ItemType.Booster4
        };

        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject doneObject;
        [SerializeField] private Button claimButton;
        [SerializeField] private GameObject[] rewardItems;
        [SerializeField] private TextMeshProUGUI[] rewardTexts;
        [SerializeField] private GameObject[] unusedObjects;

        private Action _onClaim;

        private void Awake()
        {
            if (claimButton != null)
                claimButton.onClick.AddListener(() => _onClaim?.Invoke());
        }

        public void Bind(IReadOnlyList<RewardData> rewards, Action onClaim)
        {
            _onClaim = onClaim;
            foreach (GameObject unused in unusedObjects)
                if (unused != null)
                    unused.SetActive(false);

            for (int slot = 0; slot < rewardItems.Length; slot++)
                ApplySlot(slot, rewards);
        }

        public void SetState(StageState state)
        {
            gameObject.SetActive(state != StageState.Empty);
            SetActive(lockObject, state == StageState.Locked || state == StageState.RequiresPremium);
            SetActive(doneObject, state == StageState.Claimed);
            if (claimButton != null)
                claimButton.gameObject.SetActive(state == StageState.Claimable);
        }

        private void ApplySlot(int slot, IReadOnlyList<RewardData> rewards)
        {
            GameObject item = rewardItems[slot];
            if (item == null)
                return;

            bool found = TryFind(rewards, SlotTypes[slot], out RewardData reward);
            item.SetActive(found);
            if (found && slot < rewardTexts.Length && rewardTexts[slot] != null)
                rewardTexts[slot].text = BattlePassFormat.Amount(reward);
        }

        private static bool TryFind(IReadOnlyList<RewardData> rewards, ItemType type, out RewardData reward)
        {
            for (int i = 0; i < rewards.Count; i++)
            {
                if (rewards[i].itemType != type)
                    continue;

                reward = rewards[i];
                return true;
            }

            reward = default;
            return false;
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }
    }
}
