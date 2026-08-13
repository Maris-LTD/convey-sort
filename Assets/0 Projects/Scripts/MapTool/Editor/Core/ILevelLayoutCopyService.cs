using System;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    [Serializable]
    public class LevelLayoutCopyOptions
    {
        [Tooltip("Copy cả width/height (kích thước vùng chơi, camera fit theo nó).")]
        public bool copyMapSize = true;

        [Tooltip("Copy số ball + vị trí light. Nên bật: số ball phải khớp tổng length spline mới đúng out of duration.")]
        public bool copyLight = true;

        [Tooltip("Copy hướng dòng chảy (moveDir).")]
        public bool copyMoveDir = true;

        [Tooltip("Holder hiện tại nhiều hơn level nguồn: rải số thừa lên điểm ngẫu nhiên trên path. Tắt = giữ nguyên vị trí cũ.")]
        public bool spreadExtraHolders = true;
    }

    public class LevelLayoutCopyResult
    {
        public bool ok;
        public int tracks;
        public int holdersMoved;
        public int continueHoldersMoved;
        public int extraHolders;
        public int unusedPositions;
        public string message = string.Empty;
    }

    // Copy phần "layout" của 1 level khác vào map đang mở: path, vị trí/hướng holder, speed + out of duration.
    // Nội dung holder (mover, modifier, isContinue) của map hiện tại được giữ nguyên.
    public interface ILevelLayoutCopyService
    {
        LevelLayoutCopyResult Copy(MapAuthoringContext context, string compressedText,
            LevelLayoutCopyOptions options);

        // Mô tả ngắn level nguồn để hiện lên window trước khi copy.
        string Describe(string compressedText);
    }
}
