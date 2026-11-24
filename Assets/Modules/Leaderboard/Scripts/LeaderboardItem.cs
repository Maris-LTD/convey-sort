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

        [Header("Rank Visuals")]
        [SerializeField] private Image imgRankBadge;
        [SerializeField] private Sprite badgeRank1;
        [SerializeField] private Sprite badgeRank2;
        [SerializeField] private Sprite badgeRank3;
        [SerializeField] private Color colorRank1 = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color colorRank2 = new Color(0.85f, 0.85f, 0.85f);
        [SerializeField] private Color colorRank3 = new Color(0.8f, 0.5f, 0.2f);
        [SerializeField] private Color colorRankDefault = Color.white;

        [Header("Country / Flag")]
        [SerializeField] private Image imgFlag;
        [SerializeField] private TMP_Text txtCountryCode;

        [Header("MyRows")]
        [SerializeField] private GameObject meHighlight;
        [SerializeField] private Color myTextColor;
        [SerializeField] private bool applyMyColorToRankAndScore;
        [SerializeField] private Color defaultScoreColor = Color.white;
        [SerializeField] private GameObject cursorHighlight;
        [SerializeField] private GoldenProfileView goldenProfile;
        [SerializeField] private TMP_Text txtGoldenName;

        public int DataIndex { get; set; } = -1;

        public RectTransform RectTransform => (RectTransform)transform;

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

        public void Setup(LeaderboardData data)
        {
            if (txtRank != null)
            {
                txtRank.text = data.Rank.ToString();
                if (applyMyColorToRankAndScore && data.IsMe && data.Rank > 3) txtRank.color = myTextColor;
                else if (data.Rank == 1) txtRank.color = colorRank1;
                else if (data.Rank == 2) txtRank.color = colorRank2;
                else if (data.Rank == 3) txtRank.color = colorRank3;
                else txtRank.color = colorRankDefault;
            }

            if (imgRankBadge != null)
            {
                Sprite badge = null;
                if (data.Rank == 1) badge = badgeRank1;
                else if (data.Rank == 2) badge = badgeRank2;
                else if (data.Rank == 3) badge = badgeRank3;

                if (badge != null)
                {
                    imgRankBadge.sprite = badge;
                    imgRankBadge.gameObject.SetActive(true);
                }
                else
                {
                    imgRankBadge.gameObject.SetActive(false);
                }
            }

            if (txtName != null)
            {
                txtName.text = data.UserName;
                txtName.color = data.IsMe ? myTextColor : Color.white;
            }

            if (txtGoldenName != null)
                txtGoldenName.text = data.UserName;

            if (txtScore != null)
            {
                txtScore.text = data.Score.ToString();
                if (applyMyColorToRankAndScore)
                    txtScore.color = data.IsMe ? myTextColor : defaultScoreColor;
            }

            if (imgAvatar != null)
                imgAvatar.sprite = data.Avatar;

            if (txtCountryCode != null)
            {
                txtCountryCode.text = data.CountryCode ?? string.Empty;
                txtCountryCode.gameObject.SetActive(!string.IsNullOrEmpty(data.CountryCode));
            }

            if (imgFlag != null)
            {
                var flagSprite = CountryFlagHelper.GetFlag(data.CountryCode);
                if (flagSprite != null)
                {
                    imgFlag.sprite = flagSprite;
                    imgFlag.gameObject.SetActive(true);
                }
                else
                {
                    imgFlag.gameObject.SetActive(false);
                }
            }

            if (meHighlight != null)
                meHighlight.SetActive(data.IsMe);

            if (goldenProfile != null)
                goldenProfile.SetIsPlayer(false);

            if (cursorHighlight != null)
                cursorHighlight.SetActive(data.IsMe);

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
