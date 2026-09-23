namespace Games.Modules.Leaderboard
{
    public interface ISeasonProvider
    {
        SeasonInfo GetCurrentSeason();
        SeasonInfo GetSeasonById(long id);
    }
}
