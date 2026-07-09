namespace MNV
{
    public interface ISeasonProvider
    {
        SeasonInfo GetCurrentSeason();
        SeasonInfo GetSeasonById(long id);
    }
}
