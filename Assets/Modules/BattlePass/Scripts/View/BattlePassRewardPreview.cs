using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Economy;
using TMPro;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public class BattlePassRewardPreview : MonoBehaviour
    {
        [SerializeField] private GameObject[] rewardItems;
        [SerializeField] private TextMeshProUGUI[] rewardTexts;
        [SerializeField] private GameObject messageObject;
        [SerializeField] private float popDuration = 0.3f;
        [SerializeField] private float holdDuration = 1.5f;

        private Sequence _sequence;

        public void Bind(IReadOnlyList<RewardData> rewards)
        {
            if (messageObject != null)
                messageObject.SetActive(false);

            for (int slot = 0; slot < rewardItems.Length; slot++)
            {
                GameObject item = rewardItems[slot];
                if (item == null)
                    continue;

                bool found = BattlePassRewardSlots.TryFind(rewards, slot, out RewardData reward);
                item.SetActive(found);
                if (found && slot < rewardTexts.Length && rewardTexts[slot] != null)
                    rewardTexts[slot].text = BattlePassFormat.Amount(reward);
            }

            HideImmediate();
        }

        public void Show()
        {
            KillSequence();
            gameObject.SetActive(true);
            transform.localScale = Vector3.zero;

            _sequence = DOTween.Sequence()
                .Append(transform.DOScale(1f, popDuration).SetEase(Ease.OutBack))
                .AppendInterval(holdDuration)
                .Append(transform.DOScale(0f, popDuration).SetEase(Ease.InBack))
                .OnComplete(HideImmediate)
                .SetLink(gameObject);
        }

        public void HideImmediate()
        {
            KillSequence();
            transform.localScale = Vector3.one;
            gameObject.SetActive(false);
        }

        private void KillSequence()
        {
            if (_sequence == null)
                return;

            Sequence running = _sequence;
            _sequence = null;
            running.Kill();
        }

        private void OnDisable()
        {
            KillSequence();
        }
    }
}
