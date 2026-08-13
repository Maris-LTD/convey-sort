using System;
using System.Collections.Generic;
using BallSort.Gameplay.Board;
using Sirenix.OdinInspector;

namespace BallSort.MapTool.Editor
{
    [Serializable]
    public class LevelSpacingReport
    {
        [TableColumnWidth(110, false), LabelText("Level")] public string level;
        [TableColumnWidth(70, false), LabelText("Kết quả")] public string status;
        [TableColumnWidth(55, false), LabelText("Ball")] public int balls;
        [TableColumnWidth(95, false), LabelText("Cho phép")] public string allowed;
        [TableColumnWidth(80, false), LabelText("Length")] public string length;
        [TableColumnWidth(95, false), LabelText("Velocity")] public string velocity;
        [TableColumnWidth(90, false), LabelText("Out of holder")] public string outDuration;
        [TableColumnWidth(95, false), LabelText("Mục tiêu")] public string targetDuration;
        [LabelText("Ghi chú")] public string note;

        [HideInTables] public bool passed;
        [HideInTables] public string assetPath;
    }

    public interface ILevelSpacingCheckService
    {
        // Kiểm tra mọi file *.txt trong folder theo khoảng ball hợp lệ. Trả về 1 dòng cho mỗi file.
        List<LevelSpacingReport> CheckFolder(string folderPath, PathTrack pathTrackPrefab);
    }
}
