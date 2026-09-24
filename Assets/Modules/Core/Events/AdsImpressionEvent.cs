namespace Games.Core.Events
{
    public struct AdsImpressionEvent
    {
        public bool IsInterstitial;
        public bool IsOpen;
        public string Placement;
    }
}
