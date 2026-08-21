using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class HolderSwapService : IHolderSwapService
    {
        private const string UndoSwap = "Swap Holders";

        private readonly IHolderAuthoringService _holderService = new HolderAuthoringService();

        public bool Swap(MapAuthoringContext context, HolderView a, HolderView b)
        {
            if (context == null || a == null || b == null || a == b) return false;

            var aEntry = context.GetHolderEntry(a);
            var bEntry = context.GetHolderEntry(b);
            if (aEntry == null || bEntry == null) return false;

            Undo.RecordObject(context, UndoSwap);
            Undo.RecordObject(a.transform, UndoSwap);
            Undo.RecordObject(b.transform, UndoSwap);

            (aEntry.linkedTrack, bEntry.linkedTrack) = (bEntry.linkedTrack, aEntry.linkedTrack);
            (aEntry.flipped, bEntry.flipped) = (bEntry.flipped, aEntry.flipped);

            Vector3 aPosition = a.transform.position;
            Quaternion aRotation = a.transform.rotation;
            a.transform.SetPositionAndRotation(b.transform.position, b.transform.rotation);
            b.transform.SetPositionAndRotation(aPosition, aRotation);

            EditorUtility.SetDirty(context);

            _holderService.SnapToPath(context, a);
            _holderService.SnapToPath(context, b);
            return true;
        }
    }
}
