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
        ButtonClick,
        PopupOpen,
        PopupClose,

        CoinFly,
        CoinCollect,

        Match,
        Explosion,

        Win,
        Lose
    }

    public enum MusicId
    {
        Lobby,
        Gameplay,
        Victory
    }
}