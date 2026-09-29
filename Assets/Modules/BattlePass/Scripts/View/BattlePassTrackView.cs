using System;
using System.Collections.Generic;
using Games.Core.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassTrackView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject doneObject;
        [SerializeField] private Button claimButton;
        [SerializeField] private GameObject[] rewardItems;
        [SerializeField] private TextMeshProUGUI[] rewardTexts;
        [SerializeField] private GameObject[] chestItems;
        [SerializeField] private GameObject specialItem;
        [SerializeField] private BattlePassRewardPreview preview;
        [SerializeField] private GameObject[] unusedObjects;

        private Action _onClaim;
        private BattlePassStageItem _stageItem;
        private int _chestIndex = -1;

        private void Awake()
        {
            _stageItem = GetComponentInParent<BattlePassStageItem>();
            if (claimButton != null)
                claimButton.onClick.AddListener(() => _onClaim?.Invoke());
        }

        public void Bind(IReadOnlyList<RewardData> rewards, Action onClaim)
        {
            _onClaim = onClaim;
            HideUnused();
            SetActive(specialItem, false);

            _chestIndex = ChestIndexFor(BattlePassRewardSlots.CountTypes(rewards));
            for (int i = 0; i < chestItems.Length; i++)
                SetActive(chestItems[i], i == _chestIndex);

            for (int slot = 0; slot < rewardItems.Length; slot++)
            {
                if (_chestIndex >= 0)
                    SetActive(rewardItems[slot], false);
                else
                    ApplySlot(slot, rewards);
            }

            if (preview != null)
                preview.Bind(rewards);
        }

        public void BindSpecial()
        {
            _onClaim = null;
            HideUnused();
            _chestIndex = -1;
            foreach (GameObject chest in chestItems)
                SetActive(chest, false);
            foreach (GameObject item in rewardItems)
                SetActive(item, false);
            SetActive(specialItem, true);
        }

        public void SetState(StageState state)
        {
            gameObject.SetActive(state != StageState.Empty);
            SetActive(lockObject, state == StageState.Locked || state == StageState.RequiresPremium);
            SetActive(doneObject, state == StageState.Claimed);
            if (claimButton != null)
                claimButton.gameObject.SetActive(state == StageState.Claimable);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (preview == null || !IsChestHit(eventData.pointerCurrentRaycast.gameObject))
                return;

            if (_stageItem != null)
                _stageItem.transform.SetAsLastSibling();
            preview.Show();
        }

        private bool IsChestHit(GameObject hit)
        {
            if (hit == null || _chestIndex < 0 || _chestIndex >= chestItems.Length)
                return false;

            return IsWithin(hit, chestItems[_chestIndex]) || IsWithin(hit, lockObject) || IsWithin(hit, doneObject);
        }

        private static bool IsWithin(GameObject hit, GameObject target)
        {
            return target != null && hit.transform.IsChildOf(target.transform);
        }

        private int ChestIndexFor(int typeCount)
        {
            if (typeCount <= 1 || chestItems == null || chestItems.Length == 0)
                return -1;

            return Mathf.Min(typeCount - 2, chestItems.Length - 1);
        }

        private void ApplySlot(int slot, IReadOnlyList<RewardData> rewards)
        {
            GameObject item = rewardItems[slot];
            if (item == null)
                return;

            bool found = BattlePassRewardSlots.TryFind(rewards, slot, out RewardData reward);
            item.SetActive(found);
            if (found && slot < rewardTexts.Length && rewardTexts[slot] != null)
                rewardTexts[slot].text = BattlePassFormat.Amount(reward);
        }

        private void HideUnused()
        {
            foreach (GameObject unused in unusedObjects)
                SetActive(unused, false);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }
    }
}
