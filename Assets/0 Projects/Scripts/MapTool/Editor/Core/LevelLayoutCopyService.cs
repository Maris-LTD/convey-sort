using BallSort.GameData;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class LevelLayoutCopyService : ILevelLayoutCopyService
    {
        private const string UndoName = "Copy Layout";

        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();
        private readonly IModifierPreviewService _modifierPreviewService = new ModifierPreviewService();
        private readonly ILightAuthoringService _lightService = new LightAuthoringService();

        public LevelLayoutCopyResult Copy(MapAuthoringContext context, string compressedText,
            LevelLayoutCopyOptions options)
        {
            var result = new LevelLayoutCopyResult();
            options ??= new LevelLayoutCopyOptions();

            if (context == null)
            {
                result.message = "Không tìm thấy map đang mở.";
                return result;
            }
            if (!TryRead(compressedText, out var data, out string error))
            {
                result.message = error;
                return result;
            }

            Undo.RegisterFullObjectHierarchyUndo(context.gameObject, UndoName);

            var movement = LevelMovementValues.FromLevel(data);
            context.SetSpeedMoving(movement.Velocity);
            context.SetDefaultOutOfDuration(movement.Duration);
            if (options.copyMapSize) context.SetSize(data.width, data.height);
            if (options.copyMoveDir) context.SetMoveDir(data.moveDir);

            result.tracks = LevelPathRebuilder.Replace(context, data.pathData, UndoName);

            var placed = LevelLayoutHolderPlacer.Apply(context, data, options.spreadExtraHolders);
            result.holdersMoved = placed.normalMoved;
            result.continueHoldersMoved = placed.continueMoved;
            result.extraHolders = placed.extras;
            result.unusedPositions = placed.unusedPositions;

            if (options.copyLight) CopyLight(context, data.lightData);

            EditorUtility.SetDirty(context);

            // Holder vừa đổi transform: dựng lại preview modifier trước (Star ghi đè slot), rồi mover theo slot đó.
            _modifierPreviewService.RefreshAll(context);
            _moverService.RefreshAll(context);

            result.ok = true;
            result.message = BuildMessage(result, movement);
            Debug.Log($"[LevelLayoutCopyService] {result.message}", context);
            return result;
        }

        public string Describe(string compressedText)
        {
            if (!TryRead(compressedText, out var data, out string error)) return error;

            var movement = LevelMovementValues.FromLevel(data);
            int holders = data.holders?.Count ?? 0;
            int continueHolders = data.continueHolders?.Count ?? 0;
            return $"{data.pathData?.Count ?? 0} path · {holders} holder (+{continueHolders} continue) · " +
                   $"{data.lightData?.number ?? 0} ball · velocity {movement.Velocity:0.###} · " +
                   $"out of duration {movement.Duration:0.###}s · map {data.width:0.##}×{data.height:0.##}";
        }

        private void CopyLight(MapAuthoringContext context, LightData lightData)
        {
            if (lightData == null) return;

            context.SetLightNumber(lightData.number);
            context.SetExtraNumber(lightData.extraNumber);

            var light = context.LightView;
            if (light == null) light = _lightService.SpawnOrSelect(context);
            if (light == null) return;

            Undo.RecordObject(light.transform, UndoName);
            light.transform.position = new Vector3(lightData.position.x, lightData.position.y, lightData.position.z);
            light.transform.localScale = Vector3.one * lightData.GetScale();
            _lightService.RefreshLabel(context);
        }

        private static string BuildMessage(LevelLayoutCopyResult result, LevelMovementValues movement)
        {
            string message = $"Đã copy layout: {result.tracks} path, " +
                             $"{result.holdersMoved} holder + {result.continueHoldersMoved} continue được đặt lại, " +
                             $"velocity {movement.Velocity:0.###} / out of duration {movement.Duration:0.###}s.";

            if (result.extraHolders > 0)
            {
                message += $" {result.extraHolders} holder thừa được rải ngẫu nhiên lên path (kiểm tra lại vị trí).";
            }
            if (result.unusedPositions > 0)
            {
                message += $" Level nguồn còn {result.unusedPositions} vị trí chưa dùng vì map hiện tại ít holder hơn.";
            }
            return message;
        }

        private static bool TryRead(string compressedText, out LevelData data, out string error)
        {
            data = null;
            error = string.Empty;

            if (string.IsNullOrEmpty(compressedText))
            {
                error = "Chưa chọn file level nguồn.";
                return false;
            }

            try
            {
                data = JsonConvert.DeserializeObject<LevelData>(GzipStringHelper.Decompress(compressedText));
            }
            catch (System.Exception ex)
            {
                error = $"Không đọc được level nguồn: {ex.Message}";
                return false;
            }

            if (data == null)
            {
                error = "Level nguồn rỗng.";
                return false;
            }
            if (data.pathData == null || data.pathData.Count == 0)
            {
                error = "Level nguồn không có path data.";
                return false;
            }

            return true;
        }
    }
}
