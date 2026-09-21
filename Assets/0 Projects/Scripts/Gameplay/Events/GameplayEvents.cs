using BallSort.GameData;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// Event fired when a Mover starts being released from a Holder.
    /// </summary>
    public struct MoverReleasedFromHolderEvent
    {
        public Holder Holder;
        public int SlotIndex;
        public Mover Mover;
        public float Delay;
    }

    public struct MoverViewReleasedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Event fired when a Mover is received in a Holder slot.
    /// </summary>
    public struct MoverArrivedInHolderEvent
    {
        public Holder Holder;
        public int SlotIndex;
        public Mover Mover;
    }

    public struct MoverViewArrivedInHolderEvent
    {
    }

    /// <summary>
    /// Event fired when the active count of movers on splines changes.
    /// </summary>
    public struct MoversCountChangedEvent
    {
        public int ActiveCount;
        public int MaxCount;
    }

    public struct MaxSlotChangedEvent
    {
        public int NewMaxCount;
    }

    /// <summary>
    /// Event fired when a Level is set up.
    /// </summary>
    public struct LevelSetUpEvent
    {
    }
    
    /// <summary>
    /// Event fired when all movers in a release group/batch have finished being released.
    /// </summary>
    public struct HolderReleaseCompletedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Event fired when a Holder is completed (all slots filled with the same color, animations done).
    /// </summary>
    public struct HolderCompletedEvent
    {
        public Holder Holder;
        public int CompletedColor;
    }

    /// <summary>
    /// Event fired when a new Holder is spawned (e.g. during continue logic).
    /// </summary>
    public struct HolderSpawnedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Ball trong holder bị đổi chỗ mà không có ball nào ra/vào (shuffle booster). Mechanic phụ thuộc vị
    /// trí trong holder (nắp Hidden xét ô phía trên) phải xét lại ở đây.
    /// </summary>
    public struct HolderMoversRearrangedEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Event fired to request continuing the game after a loss.
    /// </summary>
    public struct ContinueGameEvent
    {
        public bool isReward;
    }

    /// <summary>
    /// Event fired to request playing/starting a specific level.
    /// </summary>
    public struct PlayLevelEvent
    {
        public int LevelIndex;
    }

    /// <summary>
    /// Event fired when the game is won.
    /// </summary>
    public struct GameWonEvent
    {
    }

    /// <summary>
    /// Fired the moment the outcome is a forced win (last group released, only correct
    /// movers remain in flight). UI locks + time scale speeds up until the real GameWon.
    /// </summary>
    public struct GuaranteedWinEvent
    {
    }

    /// <summary>
    /// Fired when a forced win did not resolve into a real win within the watchdog window:
    /// the input lock and the sped-up time scale are released so the level stays playable.
    /// </summary>
    public struct GuaranteedWinCancelledEvent
    {
    }

    /// <summary>
    /// Event fired when the game is lost.
    /// </summary>
    public struct GameLostEvent
    {
        public System.Collections.Generic.List<string> ReasonIds;
    }

    public struct GameRetryEvent
    {
        
    }
    
    public struct BoosterConsumedEvent
    {
        public BoosterType type;
        public bool isFreeBooster;
    }

    public struct BoosterQuantityChangedEvent
    {
        public BoosterType type;
        public int quantity;
        public bool unlocked;
    }

    public struct RequestUseBoosterEvent
    {
        public BoosterType type;
        public bool isFreeBooster;
        public UnityEngine.RectTransform sourceRect;
    }

    public struct BoosterPurchasedEvent
    {
        public BoosterType type;
        public int quantity;

        // Hằng Source.* của registry (coin / rewarded_ad). Nơi cộng booster (DefaultBoosterInventory)
        // không biết người chơi lấy booster bằng cách nào nên phải đi kèm event.
        public string source;
    }

    public struct BoosterItemArrivedEvent
    {
        public BoosterType type;
    }

    public struct BoosterFlyCompletedEvent
    {
        public BoosterType type;
    }

    public struct AddSlotRuntimeEvent
    {
        public int number;
    }

    public struct PlayAddSlotBoosterAnimationEvent
    {
        public UnityEngine.RectTransform FromRect;
        public System.Action OnComplete;
    }

    public struct PlayRemoveColorBoosterAnimationEvent
    {
        public UnityEngine.RectTransform FromRect;
        public System.Action OnComplete;
    }

    public struct MoverPointerDownEvent
    {
        public Mover Mover;
    }

    public struct MoverRemovedFromGameEvent
    {
        public Mover Mover;
    }

    public struct MoverEnteredPlayEvent
    {
        public Mover Mover;
    }

    public struct HolderPointerDownEvent
    {
        public Holder Holder;
    }

    /// <summary>
    /// Request to get the world position of the LightView.
    /// </summary>
    public struct GetLightViewPositionRequest
    {
    }

    public struct FocusObjectEvent
    {
        public string objType;
    }

    public struct TutorialStartedEvent
    {
        
    }

    public struct TutorialCompletedEvent
    {

    }

    public struct GetMapDimensionsRequest
    {
    }

    public struct MapDimensionsResponse
    {
        public float Width;
        public float Height;
    }

    public struct GetHolderPositionRequest
    {
        public int HolderId;
        // MoverIndex < 0: vị trí holder. >= 0: vị trí mover/slot thứ x trong holder.
        public int MoverIndex;
    }

    public struct HolderPositionResponse
    {
        public UnityEngine.Vector3 Position;
        public bool Found;
    }

    public struct HolderFocusEvent
    {
        public int holderId;
    }

    // Tutorial input focus for a booster button: while IsInputLocked is on, only the
    // focused type stays clickable. Focused = false clears the exemption.
    public struct BoosterFocusEvent
    {
        public BoosterType BoosterType;
        public bool Focused;
    }

    public struct GetBoosterButtonRectRequest
    {
        public BoosterType BoosterType;
    }

    public struct BoosterButtonRectResponse
    {
        public UnityEngine.Vector3 WorldPosition;
        public UnityEngine.Vector2 SizeDelta;
        public bool Found;
    }


    #region  Tracking Event

    public struct TrackLevelStartedEvent
    {
        public int Level;
        public LevelType Type;
        /// <summary>Hằng EntryPoint.* của registry. Rỗng -> analytics coi như vào từ map.</summary>
        public string Entry;
    }

    /// <summary>
    /// Bấm Retry giữa lúc ĐANG chơi (chưa thua). Phải publish TRƯỚC GameRetryEvent: analytics cần
    /// đọc bàn cờ còn nguyên để chốt level_quit(restart) cho lượt bị bỏ, mà GameRetryEvent thì
    /// reset bàn ngay trong cùng lượt publish.
    /// </summary>
    public struct TrackLevelRestartEvent
    {
        public int Level;
    }

    public struct TrackLevelFailedEvent
    {
        public int Level;
        public LevelType Type;
    }

    public struct TrackLevelCompletedEvent
    {
        public int Level;
        public LevelType Type;
    }

    public struct TrackLevelQuitEvent
    {
        public int Level;
        public LevelType Type;
    }

    public struct TrackAdsImpressionEvent
    {
        public bool isInter;
        public bool isOpen;
        public InterPlacement interPlacement;
        public RewardPlacement rewardPlacement;
    }

    public struct TrackLeaderBoardOpened
    {
        
    }

    #endregion
}
