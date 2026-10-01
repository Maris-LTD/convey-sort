namespace Games.Core.Services
{
    public interface IPlayerActivityLog
    {
        int DaysSinceInstall { get; }
        PlayerActivitySnapshot Capture();
    }
}
