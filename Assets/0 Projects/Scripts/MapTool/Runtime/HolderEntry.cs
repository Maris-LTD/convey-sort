using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Authoring data for one holder that does not live on the reused runtime prefab:
    /// which track it feeds into and whether it belongs to the continue-holders set.
    /// Position/rotation are read straight from <see cref="HolderView"/>'s transform.
    /// </summary>
    [Serializable]
    public class HolderEntry
    {
        [HideInInspector] public HolderView view;

        [Tooltip("trackId (path index) this holder releases movers onto. -1 = unassigned.")]
        public int linkedTrack = -1;

        [Tooltip("If true, this holder is spawned only on 'continue' (exported into continueHolders).")]
        public bool isContinue;

        [Tooltip("Drops the holder on the opposite side of the linked track (adds 180° to its facing).")]
        public bool flipped;

        [Tooltip("Primary modifier on this holder — drives capacity/size/layout (Container/SameColor/Tunnel/Lock/Star).")]
        public HolderModifierConfig modifier;

        [Tooltip("Additional modifiers stacked on top of the primary. All are exported into metaData together.")]
        public List<HolderModifierConfig> extraModifiers = new();

        [Tooltip("Ordered movers stacked in this holder (index 0 = top). Length <= holder capacity.")]
        public List<MoverEntry> movers = new();

        public HolderEntry() { }

        public HolderEntry(HolderView view)
        {
            this.view = view;
        }

        // Primary first, then extras (nulls skipped). Order defines the exported metaData order.
        public IEnumerable<HolderModifierConfig> AllModifiers()
        {
            if (modifier != null) yield return modifier;
            if (extraModifiers == null) yield break;
            foreach (var m in extraModifiers)
            {
                if (m != null) yield return m;
            }
        }

        public T FirstModifier<T>() where T : HolderModifierConfig
        {
            foreach (var m in AllModifiers())
            {
                if (m is T typed) return typed;
            }
            return null;
        }
    }
}
