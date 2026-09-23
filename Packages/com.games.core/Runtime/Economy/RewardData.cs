namespace Games.Core.Economy
{
    public struct RewardData
    {
        public ItemType itemType;
        public int amount;

        public RewardData(ItemType itemType, int amount)
        {
            this.itemType = itemType;
            this.amount = amount;
        }

        public static RewardData Coin(int amount) => new(ItemType.Coin, amount);

        public static RewardData Live(int amount) => new(ItemType.Live, amount);

        public static RewardData Booster1(int amount) => new(ItemType.Booster1, amount);

        public static RewardData Booster2(int amount) => new(ItemType.Booster2, amount);

        public static RewardData Booster3(int amount) => new(ItemType.Booster3, amount);

        public static RewardData Booster4(int amount) => new(ItemType.Booster4, amount);

        public static RewardData[] AllBooster(int amount)
        {
            return new[]
            {
                new RewardData(ItemType.Booster1, amount),
                new RewardData(ItemType.Booster2, amount),
                new RewardData(ItemType.Booster3, amount),
                new RewardData(ItemType.Booster4, amount),
            };
        }

        public static RewardData RemoveAds() => new(ItemType.RemoveAds, 1);
    }

    public enum ItemType
    {
        RemoveAds,
        Coin,
        Live,
        Booster1,
        Booster2,
        Booster3,
        Booster4
    }
}
