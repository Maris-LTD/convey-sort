using BallSort.Gameplay;
using UnityEditor;

namespace BallSort.MapTool.Editor
{
    // The shared MoverMovementData asset is the authority for velocity/out-of-holder duration. The map tool
    // only reads it, so it is resolved by asset search instead of a scene reference (the batch level checker
    // runs with no authoring scene open).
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
