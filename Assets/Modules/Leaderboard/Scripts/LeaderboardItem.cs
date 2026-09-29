using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtRank;
        [SerializeField] private TMP_Text txtName;
        [SerializeField] private TMP_Text txtScore;
        [SerializeField] private Image imgAvatar;
        [SerializeField] private GameObject chestReward;
        
        [Header("MyRows")]
        [SerializeField] private GameObject meHighlight;
        [SerializeField] private Color myTextColor;
        [SerializeField] private GameObject cursorHighlight;
        [SerializeField] private GoldenProfileView goldenProfile;
        [SerializeField] private TMP_Text txtGoldenName;

        public int DataIndex { get; set; } = -1;

        public RectTransform RectTransform
        {
            get;
            private set;
        }

        /// <summary>Rect của icon chest reward (dùng làm điểm bay của WeeklyRewardPopup).</summary>
        public RectTransform ChestRect =>
            chestReward != null ? (RectTransform)chestReward.transform : null;

        public IChestVisual Chest
        {
            get
            {
                if (chestUI == null && chestReward != null)
                    chestUI = chestReward.GetComponent<IChestVisual>();

                return chestUI;
            }
        }

        private IChestVisual chestUI;

        [Inject] private readonly IGameRemoteConfig remoteConfig;
        [Inject] private readonly IGameUserData userData;

        private void Awake()
        {
            RectTransform = GetComponent<RectTransform>();
        }

        public void Setup(LeaderboardData data)
        {
            txtRank.text = data.Rank.ToString();
            txtName.text = data.UserName;
            if (txtGoldenName != null)
                txtGoldenName.text = data.UserName;
            txtScore.text = data.Score.ToString();

            if (imgAvatar != null)
                imgAvatar.sprite = data.Avatar;

            if (meHighlight != null)
                meHighlight.SetActive(data.IsMe);

            if (goldenProfile != null)
                goldenProfile.SetIsPlayer(false);

            if (txtName != null)
            {
                txtName.color = data.IsMe ? myTextColor : Color.white;
            }

            if (cursorHighlight != null)
            {
                cursorHighlight.SetActive(data.IsMe);
            }

            if (goldenProfile != null)
                goldenProfile.SetIsPlayer(data.IsMe);

            UpdateChestReward(data.Rank);

            if (userData == null)
                return;

            if (data.IsMe)
            {
                userData.OnAvatarChange += OnAvatarChange;
                userData.OnNameChange += OnNameChange;
            }
            else
            {
                userData.OnAvatarChange -= OnAvatarChange;
                userData.OnNameChange -= OnNameChange;
            }
        }

        private void UpdateChestReward(int rank)
        {
            if (chestReward == null)
                return;

            bool hasReward = LeaderboardRewardConfig.HasReward(remoteConfig, rank);
            chestReward.SetActive(hasReward);

            if (hasReward)
            {
                LeaderboardRewardData rewardData = LeaderboardRewardConfig.GetReward(remoteConfig, rank);
                if (rewardData != null)
                {
                    if (Chest != null)
                    {
                        Chest.SetupRewards(rank, rewardData.ToRewardDataArray());
                    }
                }
            }
        }
        
        private void OnAvatarChange(Sprite avtChange)
        {
            if (imgAvatar != null)
            {
                imgAvatar.sprite = avtChange;
            }
        }

        private void OnNameChange(string playerName)
        {
            if (txtName != null)
            {
                txtName.text = playerName;
            }

            if (txtGoldenName != null)
                txtGoldenName.text = playerName;
        }
    }
}