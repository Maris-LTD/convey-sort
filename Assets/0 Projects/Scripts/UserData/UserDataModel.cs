using System;
using System.Collections.Generic;
using System.Text;
// using Random = UnityEngine.Random;

namespace MNV
{
    [Serializable]
    public class UserDataModel
    {
        public int coin;
        public int level;
        public int life;
        // UTC Ticks
        public long nextLifeRecoverTimeTicks;
        public long unlimitedLifeEndTimeTicks;
        public int maxLifeBonus;
        public long maxLifeBonusEndTimeTicks;
        public long goldenProfileEndTimeTicks;

        public string playerName;
        public int matchFail;
        public int firstTryWin;
        public int winStreakCount;
        public int highestWinStreak;
        public int avatarId;
        
        public BoosterData undoBooster;
        public BoosterData shuffleBooster;
        public BoosterData addSlotBooster;
        public BoosterData removeColorBooster;
        
        public List<int> unlockedAvatarIds;
        public List<ProductBuyed> productBuyeds;
        
        [UnityEngine.HideInInspector] public int leaderboardScore;
        [UnityEngine.HideInInspector] public long leaderboardSeasonId;
        [UnityEngine.HideInInspector] public long lastEndedSeasonId;
        [UnityEngine.HideInInspector] public int lastEndedScore;

        // MagicStreak
        [UnityEngine.HideInInspector] public int magicStreakCount;
        [UnityEngine.HideInInspector] public int magicStreakProgress;
        [UnityEngine.HideInInspector] public int magicStreakClaimedMilestones;
        [UnityEngine.HideInInspector] public long magicStreakEventStartTimeTicks;
        [UnityEngine.HideInInspector] public bool magicStreakEventCompleted;
        [UnityEngine.HideInInspector] public int magicStreakActivationWeek; // Track week (ISO 8601) event was activated to prevent re-activation
        [UnityEngine.HideInInspector] public bool magicStreakIntroScrolled;

        // Journey
        [UnityEngine.HideInInspector] public int journeyRewardClaimed;
        [UnityEngine.HideInInspector] public int journeyImageIndex;

        public bool isCollectDefaultCoin;
        private static readonly Random _rng = new Random();
        public UserDataModel()
        {
            coin = 1000;
            level = 1;
            life = 5;
            nextLifeRecoverTimeTicks = 0;

            leaderboardScore = 0;
            leaderboardSeasonId = 0;
            lastEndedSeasonId = 0;
            lastEndedScore = 0;

            magicStreakCount = 1;
            magicStreakProgress = 0;
            magicStreakClaimedMilestones = 0;
            magicStreakEventStartTimeTicks = 0;
            magicStreakEventCompleted = false;
            magicStreakActivationWeek = 0;
            magicStreakIntroScrolled = false;

            journeyRewardClaimed = -1;
            journeyImageIndex = 0;

            playerName = GenerateUsername();
            matchFail = 0;
            firstTryWin = 0;
            winStreakCount = 0;
            highestWinStreak = 0;
            avatarId = 1;
            unlockedAvatarIds = new List<int>();
            for (int i = 1; i <= 6; i++)
            {
                unlockedAvatarIds.Add(i);
            }
            productBuyeds = new List<ProductBuyed>();

            undoBooster = new();
            shuffleBooster = new();
            addSlotBooster = new();
            removeColorBooster = new();
        }


        public string GenerateUsername()
        {
            const string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            StringBuilder sb = new StringBuilder("Player_");

            for (int i = 0; i < 5; i++)
            {
                sb.Append(Chars[_rng.Next(Chars.Length)]);
            }

            return sb.ToString();
        }

    }

    [Serializable]
    public class BoosterData
    {
        public bool isCollectDefault;
        public int quantity;
    }

    [Serializable]
    public class ProductBuyed
    {
        public string productId;
        public float price;
        public int quantity;
        public long date;
        public string reciept;

        public ProductBuyed(string productId, float price, int quantity, long date, string reciept)
        {
            this.productId = productId;
            this.price = price;
            this.quantity = quantity;
            this.date = date;
            this.reciept = reciept;
        }
    }
}