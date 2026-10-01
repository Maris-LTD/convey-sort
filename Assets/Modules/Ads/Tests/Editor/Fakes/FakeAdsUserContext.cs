namespace Games.Modules.Ads.Tests
{
    public sealed class FakeAdsUserContext : IAdsUserContext
    {
        public string Segment { get; set; } = "";
        public bool IsIapUser { get; set; }
        public int Level { get; set; }
        public int SessionId { get; set; } = 1;
        public int SessionOfDay { get; set; } = 1;
        public double SessionSeconds { get; set; }

        public void StartNewSession(int sessionOfDay)
        {
            SessionId++;
            SessionOfDay = sessionOfDay;
            SessionSeconds = 0d;
        }
    }
}
