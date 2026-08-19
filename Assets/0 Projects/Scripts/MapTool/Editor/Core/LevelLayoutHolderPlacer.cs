using System.Collections.Generic;
using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Gán vị trí/hướng/track của level nguồn cho holder trong map hiện tại, ghép theo thứ tự list và tách riêng
    // normal / continue để continue holder không nhận vị trí của holder thường. Chỉ đụng transform + linkedTrack
    // + flipped: mover và modifier của map hiện tại giữ nguyên.
    public static class LevelLayoutHolderPlacer
    {
        private const string Undo = "Copy Layout";

        public struct Report
        {
            public int normalMoved;
            public int continueMoved;
            public int extras;
            public int unusedPositions;
        }

        public static Report Apply(MapAuthoringContext context, LevelData data, bool spreadExtras)
        {
            var report = new Report();
            if (context == null || data == null) return report;

            var currentNormal = new List<HolderEntry>();
            var currentContinue = new List<HolderEntry>();
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                (entry.isContinue ? currentContinue : currentNormal).Add(entry);
            }

            var extras = new List<HolderEntry>();
            report.normalMoved = ApplyGroup(currentNormal, data.holders, extras, out int unusedNormal);
            report.continueMoved = ApplyGroup(currentContinue, data.continueHolders, extras, out int unusedContinue);
            report.unusedPositions = unusedNormal + unusedContinue;
            report.extras = extras.Count;

            if (spreadExtras) Spread(context, extras);
            else DropInvalidLinks(context, extras);

            return report;
        }

        private static int ApplyGroup(List<HolderEntry> current, List<HolderData> source,
            List<HolderEntry> extras, out int unusedPositions)
        {
            int sourceCount = source?.Count ?? 0;
            int moved = 0;

            for (int i = 0; i < current.Count; i++)
            {
                if (i >= sourceCount)
                {
                    extras.Add(current[i]);
                    continue;
                }

                var hd = source[i];
                if (hd == null)
                {
                    extras.Add(current[i]);
                    continue;
                }

                Place(current[i], hd);
                moved++;
            }

            unusedPositions = Mathf.Max(0, sourceCount - moved);
            return moved;
        }

        private static void Place(HolderEntry entry, HolderData hd)
        {
            var view = entry.view;
            UnityEditor.Undo.RecordObject(view.transform, Undo);
            view.transform.position = new Vector3(hd.position.x, hd.position.y, hd.position.z);
            view.transform.rotation = Quaternion.Euler(0f, 0f, hd.rotation);

            entry.linkedTrack = hd.linkedTrack;
            entry.flipped = hd.flipped;
        }

        // Level nguồn có thể ít path hơn map cũ: link trỏ ra ngoài danh sách mới thì bỏ về -1 để validator bắt được,
        // thay vì âm thầm trỏ sang track khác.
        private static void DropInvalidLinks(MapAuthoringContext context, List<HolderEntry> extras)
        {
            foreach (var entry in extras)
            {
                if (entry.linkedTrack >= context.PathCount) entry.linkedTrack = -1;
            }
        }

        // Holder thừa so với level nguồn: rải lên một điểm ngẫu nhiên của một path bất kỳ rồi snap đúng hướng
        // dòng chảy, để không có holder nào bị bỏ lơ lửng ngoài đường.
        private static void Spread(MapAuthoringContext context, List<HolderEntry> extras)
        {
            int pathCount = context.PathCount;
            if (pathCount == 0 || extras.Count == 0) return;

            foreach (var entry in extras)
            {
                int trackId = entry.linkedTrack >= 0 && entry.linkedTrack < pathCount
                    ? entry.linkedTrack
                    : Random.Range(0, pathCount);

                var path = context.Paths[trackId];
                var spline = path != null ? path.SplineComputer : null;
                if (spline == null || spline.pointCount < 2) continue;

                double percent = Random.Range(0.05f, 0.95f);
                var snap = HolderPathSnapper.Snap(spline, spline.EvaluatePosition(percent), entry.flipped);
                if (!snap.Valid) continue;

                var view = entry.view;
                UnityEditor.Undo.RecordObject(view.transform, Undo);
                view.transform.position = snap.Position;
                view.transform.rotation = Quaternion.Euler(0f, 0f, snap.RotationZ);
                entry.linkedTrack = trackId;
            }
        }
    }
}
