namespace Games.Modules.Ads.Amobear
{
    internal sealed class AmobearShowProbe
    {
        public bool Requested { get; private set; }

        public void Reset() => Requested = false;

        public void MarkRequested() => Requested = true;
    }
}
