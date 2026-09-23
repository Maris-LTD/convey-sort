using System.Collections.Generic;
using System.IO;
using System.Linq;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class LevelSpacingCheckService : ILevelSpacingCheckService
    {
        public List<LevelSpacingReport> CheckFolder(string folderPath, PathTrack pathTrackPrefab)
        {
            var results = new List<LevelSpacingReport>();

            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                Debug.LogError($"[LevelSpacingCheckService] Không tìm thấy folder: {folderPath}");
                return results;
            }
            if (pathTrackPrefab == null)
            {
                Debug.LogError("[LevelSpacingCheckService] Thiếu prefab PathTrack — không đo được length spline.");
                return results;
            }

            var files = SortedFiles(folderPath);

            try
            {
                for (int i = 0; i < files.Count; i++)
                {
                    string file = files[i];
                    bool cancel = EditorUtility.DisplayCancelableProgressBar(
                        "Đang kiểm tra level", Path.GetFileName(file), (i + 1) / (float)files.Count);
                    if (cancel) break;

                    results.Add(Check(file, pathTrackPrefab));
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            return results;
        }

        // Numeric level names first in numeric order (0, 1, 2, 10), then the named ones alphabetically.
        private static List<string> SortedFiles(string folderPath)
        {
            return Directory.GetFiles(folderPath, "*.txt")
                .OrderBy(f => int.TryParse(Path.GetFileNameWithoutExtension(f), out int n) ? 0 : 1)
                .ThenBy(f => int.TryParse(Path.GetFileNameWithoutExtension(f), out int n) ? n : 0)
                .ThenBy(Path.GetFileNameWithoutExtension)
                .ToList();
        }

        private static LevelSpacingReport Check(string file, PathTrack prefab)
        {
            var report = new LevelSpacingReport
            {
                level = Path.GetFileNameWithoutExtension(file),
                assetPath = file.Replace('\\', '/'),
            };

            LevelData data;
            try
            {
                string json = GzipStringHelper.Decompress(File.ReadAllText(file));
                data = JsonConvert.DeserializeObject<LevelData>(json);
            }
            catch (System.Exception ex)
            {
                return Fail(report, "LỖI", $"Không đọc được level: {ex.Message}");
            }

            report.holders = data?.holders?.Count ?? 0;
            report.continueHolders = data?.continueHolders?.Count ?? 0;

            if (data?.pathData == null || data.pathData.Count == 0)
            {
                return Fail(report, "LỖI", "Level không có path data.");
            }

            int balls = (data.lightData?.number ?? 0) + (data.lightData?.extraNumber ?? 0);
            float length = SplineLengthProbe.TotalLength(data.pathData, prefab);
            var movement = LevelMovementValues.FromLevel(data);
            var budget = BallSpacingBudget.Create(movement, length, balls);

            report.balls = balls;
            report.length = $"{length:0.##}";
            report.allowed = budget.Valid ? budget.RangeLabel : "-";
            // Level cũ không khai báo movement -> runtime dùng fallback cố định, đánh dấu để phân biệt.
            string source = movement.Authored ? string.Empty : " (fallback)";
            report.velocity = budget.Valid ? $"{budget.Velocity:0.###}{source}" : "-";
            report.velocityValue = budget.Velocity;
            report.outDuration = budget.BallCount > 0 ? $"{budget.CurrentDuration:0.###}s" : "-";
            report.outDurationValue = budget.CurrentDuration;
            report.targetDuration = budget.Valid ? $"{budget.BaseDuration:0.###}s{source}" : "-";

            if (!budget.Valid) return Fail(report, "LỖI",
                "speedMoving / defaultOutOfDuration của level không hợp lệ.");
            if (balls <= 0) return Fail(report, "SAI", "Light number (số ball) = 0.");

            if (!budget.HasFeasibleCount)
            {
                return Fail(report, "SAI",
                    $"Length không có số ball nào hợp lệ; với {balls} ball thì length phải là " +
                    $"{budget.LengthMinFor(balls):0.##}–{budget.LengthMaxFor(balls):0.##}.");
            }

            if (!budget.InRange)
            {
                return Fail(report, "SAI",
                    $"Out of holder {budget.CurrentDuration:0.###}s không nằm trong " +
                    $"{budget.DurationMin:0.###}–{budget.DurationMax:0.###}s. " +
                    $"Dùng {budget.MinBalls}–{budget.MaxBalls} ball, hoặc length " +
                    $"{budget.LengthMinFor(balls):0.##}–{budget.LengthMaxFor(balls):0.##}.");
            }

            report.status = "OK";
            report.passed = true;
            report.note = string.Empty;
            return report;
        }

        private static LevelSpacingReport Fail(LevelSpacingReport report, string status, string note)
        {
            report.status = status;
            report.note = note;
            report.passed = false;
            return report;
        }
    }
}
