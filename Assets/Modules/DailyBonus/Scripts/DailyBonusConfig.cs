using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.DailyBonus
{
    /// <summary>Một mức quà trong pool. <see cref="weight"/> = số slot mà mức này chiếm trong bảng
    /// config (Coin 100 xuất hiện 3 dòng -> weight 3), thay cho việc phải khai trùng 3 lần.</summary>
    [Serializable]
    public class DailyBonusRewardEntry
    {
        public int amount;

        [Min(1)] [Tooltip("Tỉ lệ được bốc vào 8 ô filler. Càng cao càng dễ ra.")]
        public int weight = 1;
    }

    /// <summary>Một cột trong bảng config: chọn ItemType một lần rồi liệt kê các mức amount.</summary>
    [Serializable]
    public class DailyBonusRewardGroup
    {
        public ItemType itemType;
        public List<DailyBonusRewardEntry> amounts = new();
    }

    /// <summary>Một mức quà đã phẳng hoá kèm trọng số, dùng cho bước bốc random.</summary>
    public readonly struct DailyBonusPoolEntry
    {
        public readonly RewardData Reward;
        public readonly int Weight;

        public DailyBonusPoolEntry(RewardData reward, int weight)
        {
            Reward = reward;
            Weight = weight;
        }
    }

    [CreateAssetMenu(fileName = nameof(DailyBonusConfig), menuName = "Games/DailyBonus/" + nameof(DailyBonusConfig))]
    public class DailyBonusConfig : ScriptableObject
    {
        [Header("Config")] [SerializeField] private int startAtLevel = 15;

        [SerializeField] private int maxClaimDays = 15;

        [SerializeField] private DailyBonusThresholds d0Thresholds = DailyBonusThresholds.DefaultD0();
        [SerializeField] private DailyBonusThresholds d1PlusThresholds = DailyBonusThresholds.DefaultD1Plus();

        [Tooltip("Pool quà cho 8 ô thua. Mỗi group = 1 cột trong bảng config.")]
        [SerializeField] private List<DailyBonusRewardGroup> fillerPool = new();

        [SerializeField] private DailyBonusRewardRules rewardRules = new();

        [Header("Debug")]
        [SerializeField] private bool debugAlwaysShow;

        [Tooltip("Ép ra case exception (2 quà: unlimited life + booster/coin) để test, " +
                 "bỏ qua điều kiện lose-group và ngưỡng coin/booster.")]
        [SerializeField] private bool debugForceExceptionCase;

        public int StartAtLevel => startAtLevel;

        // = 0 thì HasClaimedAllDays luôn true -> popup không bao giờ hiện và chết âm thầm.
        public int MaxClaimDays => Mathf.Max(1, maxClaimDays);
        public bool DebugAlwaysShow => debugAlwaysShow && Debug.isDebugBuild;
        public bool DebugForceExceptionCase => debugForceExceptionCase && Debug.isDebugBuild;
        public DailyBonusRewardRules RewardRules => rewardRules;
        
        public DailyBonusThresholds GetThresholds(bool isD0)=> isD0? d0Thresholds : d1PlusThresholds;

        /// <summary>Phẳng hoá bảng config thành danh sách (quà, trọng số) để bốc random.</summary>
        public List<DailyBonusPoolEntry> GetFillerPool()
        {
            List<DailyBonusPoolEntry> result = new(fillerPool.Count * 4);
            foreach (DailyBonusRewardGroup group in fillerPool)
            {
                if (group?.amounts == null)
                    continue;

                foreach (DailyBonusRewardEntry entry in group.amounts)
                {
                    // weight = 0 là dữ liệu cũ/chưa set chứ không phải designer muốn tắt dòng này.
                    result.Add(new DailyBonusPoolEntry(new RewardData(group.itemType, entry.amount),
                        Mathf.Max(1, entry.weight)));
                }
            }

            return result;
        }

    }
}