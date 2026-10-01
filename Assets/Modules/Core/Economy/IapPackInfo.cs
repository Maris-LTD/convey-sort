namespace Games.Core.Economy
{
    public readonly struct IapPackInfo
    {
        public readonly int Coin;
        public readonly int Boosters;
        public readonly int LifeMinutes;
        public readonly float Price;
        public readonly bool OneTime;

        public IapPackInfo(int coin, int boosters, int lifeMinutes, float price, bool oneTime = false)
        {
            Coin = coin;
            Boosters = boosters;
            LifeMinutes = lifeMinutes;
            Price = price;
            OneTime = oneTime;
        }
    }
}
