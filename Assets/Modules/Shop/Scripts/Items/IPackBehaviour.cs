namespace Games.Modules.Shop
{
    public enum PackCategory
    {
        Standard,
        Revive,
        OneTime
    }

    public interface IPackBehaviour
    {
        bool ValidateActiveSelf(bool validate);

        PackCategory Category => PackCategory.Standard;
    }
}
