namespace Games.Core.Services
{
    // Coin che bằng DisplayCoin được vì UI đọc qua adapter; booster/life thì UI (UILife,
    // BoosterButtonView) đọc thẳng state nên cách duy nhất để giữ chúng "chưa tới" là HOÃN
    // cộng thật cho tới khi item bay tới đích. FlushPending phải luôn được gọi (fly xong,
    // fly timeout, pause app) nếu không quà treo trong RAM và mất khi kill app.
    public interface IGameRewardCache
    {
        bool HasPending { get; }
        void FlushPending();
    }
}
