using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Marker on an editor-spawned Long-pair connector preview (one per groupId, parented under the map root)
    /// so the tools can find and clear them when rebuilding previews. Mirrors <see cref="FrozenGroupPreview"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public class LongMoverGroupPreview : MonoBehaviour
    {
    }
}
