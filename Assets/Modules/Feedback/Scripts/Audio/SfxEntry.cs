using System;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Feedback
{
    [Serializable]
    public class SfxEntry
    {
        [SfxId] public int id;
        public AudioClip clip;
    }
}
