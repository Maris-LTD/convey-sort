using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Marker on an editor-spawned holder-modifier preview so the tools can find and clear it on refresh.
    /// (Mover-modifier previews live under the mover preview and are cleaned with it, so they are unmarked.)
    /// </summary>
    [DisallowMultipleComponent]
    public class ModifierPreview : MonoBehaviour
    {
    }
}
