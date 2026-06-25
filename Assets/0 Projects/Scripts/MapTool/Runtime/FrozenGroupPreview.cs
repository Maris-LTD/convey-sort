using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Marker on an editor-spawned frozen-group preview (one per groupId, parented under the map root)
    /// so the tools can find and clear them when rebuilding frozen previews.
    /// </summary>
    [DisallowMultipleComponent]
    public class FrozenGroupPreview : MonoBehaviour
    {
    }
}
