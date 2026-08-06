using UnityEngine;
using System;

namespace MNV
{
    [Serializable]
    public class SfxEntry
    {
        public SfxId id;
        public AudioClip clip;
    }

    public enum SfxId
    {
        #region InGame

        TapOutSuccess = 0,
        TapOutFail,
        BallToPark,
        ParkCompleted,

        #endregion
        
        #region Win Lose

        Win = 20,
        Lose,
        FailLevel,
        Firework,
        Rit,
        PartyPopper,
        #endregion

        #region Reward

        CoinCollect = 40,
        CoinSpawn,
        RewardAppear,
        RewardCollect,

        #endregion

        #region Button

        ButtonClick  = 60,
        ButtonClickDisable,
        SettingToggle,
        ToolTipOpen,

        #endregion

        #region Popup

        FeatureScreen = 80,
        ChestDrop,
        ChestIdle,
        ChestOpen,
        ChapterUnlock,

        #endregion


        #region Event

        AutoScroll = 100,
        RewardCollectInPass,
        ProgressIncrease,
        RewardClaimable,
        Unlock,
        EventResource,
        UpStreak,
        DownStreak,

        #endregion

        #region  Trap

        HiddenUnlock,
        ContainerOpen,
        VaultOpen,
        LockKey,
        ParkSpecialCompleted,
        Frozen1,
        Frozen2,
        
        #endregion

        #region Booster

        Undo,
        Shuffle,
        Add2,
        Remove,

        #endregion

        #region Level

        HardLevel,
        
        #endregion
    }

    public enum MusicId
    {
        Lobby,
        Gameplay,
        Victory
    }
}