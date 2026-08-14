using System;
using System.Collections.Generic;
using BallSort.Gameplay.Board;
using Sirenix.OdinInspector;

namespace BallSort.MapTool.Editor
{
    [Serializable]
    public class LevelSpacingReport
    {
        // Cột resizable (tham số thứ 2 = true) để designer tự kéo rộng cột ghi chú.
        [TableColumnWidth(110), LabelText("Level")] public string level;
        [TableColumnWidth(70), LabelText("Kết quả")] public string status;
        [TableColumnWidth(55), LabelText("Ball")] public int balls;
        [TableColumnWidth(65), LabelText("Holder")] public int holders;
        [TableColumnWidth(75), LabelText("Continue")] public int continueHolders;
        [TableColumnWidth(95), LabelText("Cho phép")] public string allowed;
        [TableColumnWidth(80), LabelText("Length")] public string length;
        [TableColumnWidth(95), LabelText("Velocity")] public string velocity;
        [TableColumnWidth(90), LabelText("Out of holder")] public string outDuration;
        [TableColumnWidth(95), LabelText("Mục tiêu")] public string targetDuration;
        [LabelText("Ghi chú")] public string note;

        [HideInTables] public bool passed;
        [HideInTables] public string assetPath;

        // Giá trị số của 2 cột velocity / out of holder (cột hiển thị là string có kèm chú thích nguồn) — dùng cho filter.
        [HideInTables] public float velocityValue;
        [HideInTables] public float outDurationValue;
    }

    public interface ILevelSpacingCheckService
    {
        // Kiểm tra mọi file *.txt trong folder theo khoảng ball hợp lệ. Trả về 1 dòng cho mỗi file.
        List<LevelSpacingReport> CheckFolder(string folderPath, PathTrack pathTrackPrefab);
    }
}
