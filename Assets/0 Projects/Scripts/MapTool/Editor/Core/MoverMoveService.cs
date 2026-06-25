using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IMoverMoveService"/>. Owns the Undo/dirty/preview-refresh around moving one row
    /// of movers between holders. Rows use the same size as the gameplay shuffle so authoring matches runtime.
    /// </summary>
    public class MoverMoveService : IMoverMoveService
    {
        private const int RowSize = 2;

        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();

        public bool MoveRow(MapAuthoringContext context, HolderView source, int row, HolderView target)
        {
            if (context == null || source == null || target == null || source == target) return false;

            var se = context.GetHolderEntry(source);
            var te = context.GetHolderEntry(target);
            if (se == null || te == null || se.isContinue || te.isContinue) return false;

            int start = row * RowSize;
            if (row < 0 || start >= se.movers.Count) return false;

            int count = Mathf.Min(RowSize, se.movers.Count - start);
            if (te.movers.Count + count > HolderCapacity.Max(te, target)) return false;

            Undo.RecordObject(context, "Move Mover Row");
            var moved = se.movers.GetRange(start, count);
            se.movers.RemoveRange(start, count);
            te.movers.InsertRange(0, moved); // index 0 = top of the stack
            EditorUtility.SetDirty(context);

            _moverService.RefreshPreviews(context, source);
            _moverService.RefreshPreviews(context, target);
            return true;
        }

        public bool SwapRows(MapAuthoringContext context, HolderView aHolder, int aRow, HolderView bHolder, int bRow)
        {
            if (context == null || aHolder == null || bHolder == null) return false;

            var ae = context.GetHolderEntry(aHolder);
            var be = context.GetHolderEntry(bHolder);
            if (ae == null || be == null || ae.isContinue || be.isContinue) return false;

            int aStart = aRow * RowSize;
            int bStart = bRow * RowSize;
            if (aRow < 0 || bRow < 0 || aStart >= ae.movers.Count || bStart >= be.movers.Count) return false;

            bool sameHolder = aHolder == bHolder;
            if (sameHolder && aRow == bRow) return false;

            int aCount = Mathf.Min(RowSize, ae.movers.Count - aStart);
            int bCount = Mathf.Min(RowSize, be.movers.Count - bStart);

            // Different-size rows shift counts across holders, so guard capacity (no-op for equal sizes).
            if (!sameHolder)
            {
                if (ae.movers.Count - aCount + bCount > HolderCapacity.Max(ae, aHolder)) return false;
                if (be.movers.Count - bCount + aCount > HolderCapacity.Max(be, bHolder)) return false;
            }

            Undo.RecordObject(context, "Swap Mover Rows");
            var aSeg = ae.movers.GetRange(aStart, aCount);
            var bSeg = be.movers.GetRange(bStart, bCount);

            if (sameHolder)
            {
                // Replace the later row first so the earlier row's start index stays valid.
                if (aStart < bStart)
                {
                    ReplaceRange(ae.movers, bStart, bCount, aSeg);
                    ReplaceRange(ae.movers, aStart, aCount, bSeg);
                }
                else
                {
                    ReplaceRange(ae.movers, aStart, aCount, bSeg);
                    ReplaceRange(ae.movers, bStart, bCount, aSeg);
                }
            }
            else
            {
                ReplaceRange(ae.movers, aStart, aCount, bSeg);
                ReplaceRange(be.movers, bStart, bCount, aSeg);
            }

            EditorUtility.SetDirty(context);
            _moverService.RefreshPreviews(context, aHolder);
            if (!sameHolder) _moverService.RefreshPreviews(context, bHolder);
            return true;
        }

        private static void ReplaceRange(System.Collections.Generic.List<MoverEntry> list, int start, int count,
            System.Collections.Generic.List<MoverEntry> replacement)
        {
            list.RemoveRange(start, count);
            list.InsertRange(start, replacement);
        }
    }
}