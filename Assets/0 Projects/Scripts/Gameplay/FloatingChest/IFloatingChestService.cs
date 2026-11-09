namespace BallSort.Gameplay.FloatingChest
{
    public interface IFloatingChestService
    {
        bool CanShowChest { get; }
        bool IsCooldownActive { get; }
        float RemainingCooldownSeconds { get; }
        int RemainingClaimsToday { get; }
        int ClaimsToday { get; }
        int MaxClaimsPerDay { get; }
        float CooldownSeconds { get; }
        bool IsReadyToClaim { get; }

        FloatingChestReward RollReward();
        bool ClaimReward(FloatingChestReward reward);
        bool TryClaimChestReward(out FloatingChestReward reward);
        bool TryClaimChestReward();
    }
}
