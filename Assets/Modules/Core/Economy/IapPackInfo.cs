namespace Games.Core.Economy
{
    public readonly struct IapPackInfo
    {
        public readonly int Coin;
        public readonly int Boosters;
        public readonly int LifeMinutes;
        public readonly float Price;

        public IapPackInfo(int coin, int boosters, int lifeMinutes, float price)
        {
            Coin = coin;
            Boosters = boosters;
            LifeMinutes = lifeMinutes;
            Price = price;
        }
    }
}
