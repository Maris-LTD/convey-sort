using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class LeaderboardItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtRank;
        [SerializeField] private TMP_Text txtName;
        [SerializeField] private TMP_Text txtScore;
        [SerializeField] private Image imgAvatar;
        [SerializeField] private GameObject meHighlight;
        [SerializeField] private GameObject chestReward;

        public int DataIndex { get; set; } = -1;

        public RectTransform RectTransform
        {
            get;
            private set;
        }

        private void Awake()
        {
            RectTransform = GetComponent<RectTransform>();
        }

        public void Setup(LeaderboardData data)
        {
            txtRank.text = data.Rank.ToString();
            txtName.text = data.UserName;
            txtScore.text = data.Score.ToString();

            if (imgAvatar != null)
                imgAvatar.sprite = data.Avatar;

            if (meHighlight != null)
                meHighlight.SetActive(data.IsMe);

            UpdateChestReward(data.Rank);
        }

        private void UpdateChestReward(int rank)
        {
            if (chestReward == null)
                return;

            bool hasReward = LeaderboardRewardConfig.HasReward(rank);
            chestReward.SetActive(hasReward);

            if (hasReward)
            {
                LeaderboardRewardData rewardData = LeaderboardRewardConfig.GetReward(rank);
                if (rewardData != null)
                {
                    ChestUI chestUI = chestReward.GetComponent<ChestUI>();
                    if (chestUI != null)
                    {
                        chestUI.SetupRewards(rewardData.ToRewardDataArray());
                    }
                }
            }
        }
    }
}