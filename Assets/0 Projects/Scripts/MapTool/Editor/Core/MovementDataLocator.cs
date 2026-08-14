using BallSort.Gameplay;
using UnityEditor;

namespace BallSort.MapTool.Editor
{
    // Velocity/out-of-holder duration are authored per level now, so the shared asset is only read to SHOW its
    // current state (runtime overwrites it on every level setup). Resolved by asset search instead of a scene
    // reference because the batch level checker runs with no authoring scene open.
    public static class MovementDataLocator
    {
        private static MoverMovementData _cached;

        public static MoverMovementData Find()
        {
            if (_cached != null) return _cached;

            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(MoverMovementData)}"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var data = AssetDatabase.LoadAssetAtPath<MoverMovementData>(path);
                if (data == null) continue;
                _cached = data;
                break;
            }

            return _cached;
        }
    }
}
