namespace Games.Modules.Shop
{
    public enum PackCategory
    {
        Standard,
        Revive,
        OneTime,
        Featured
    }

    public interface IPackBehaviour
    {
        bool ValidateActiveSelf(bool validate);

        PackCategory Category => PackCategory.Standard;
    }
}
