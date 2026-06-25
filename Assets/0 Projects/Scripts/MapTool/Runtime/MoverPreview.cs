using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Marker placed on an editor-spawned mover preview so the tools can map a scene selection back to
    /// its (holder, index) in the map document. Previews are regenerated from data and not saved.
    /// </summary>
    [DisallowMultipleComponent]
    [SelectionBase]
    public class MoverPreview : MonoBehaviour
    {
        public int index;
    }
}
