using System;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Authoring data for one glass tunnel. The tunnel belongs to the road, not to a holder, so it stores
    /// no track index and no holder list: the designer drags the two handles and everything else — the
    /// length, the curvature, and which parks get sealed — is derived from the road at export/load time.
    /// </summary>
    [Serializable]
    public class GlassConveyorEntry
    {
        [HideInInspector] public GlassConveyorView view;

        [Tooltip("Drag this in the scene to set where the tunnel begins. It snaps onto the nearest road.")]
        [HideInInspector] public Transform startHandle;

        [Tooltip("Drag this in the scene to set where the tunnel ends. It snaps onto the nearest road.")]
        [HideInInspector] public Transform endHandle;

        [Tooltip("Parks that must be completed before this tunnel opens. 0 = starts open.")]
        [MinValue(0)]
        public int requiredCompletions = 1;

        [Tooltip("0 = place nodes only where the road bends (a straight run gets just its two ends). " +
                 "Set a number to force that many, evenly spaced.")]
        [MinValue(0)]
        public int nodeCount;

        [Tooltip("Cross-section width multiplier. 1 = the width the tunnel mesh was modelled at. " +
                 "Use 'Match Road Width' in the Glass Conveyor window to set it from the road.")]
        [MinValue(0.01f)]
        public float widthScale = 1f;

        [Tooltip("Lift toward the camera (+Z). 0 = the road's own depth. Raise it only if the glass " +
                 "z-fights the road or needs to draw over the cars (they sit at 0.3).")]
        public float depthOffset = GlassConveyorFitter.DefaultDepthOffset;

        [Tooltip("Sideways nudge across the road, in world units. 0 = centred. Fit already cancels an " +
                 "off-centre mesh pivot, so leave this at 0 unless you want a deliberate lean.")]
        public float lateralOffset;

        public GlassConveyorEntry() { }

        public GlassConveyorEntry(GlassConveyorView view, Transform startHandle, Transform endHandle)
        {
            this.view = view;
            this.startHandle = startHandle;
            this.endHandle = endHandle;
        }

        public bool IsValid => view != null && startHandle != null && endHandle != null;
    }
}
