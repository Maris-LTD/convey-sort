using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Bảng lộ diện của camouflage — dữ liệu cấp level, không phải inspector của ball đang chọn (khác
    /// <see cref="MoverDataWindow"/> ở điểm đó). Mỗi màu ngụy trang có một danh sách thứ tự cố định: camo
    /// ball được lột lần lượt nhận entry kế tiếp, bất kể nó nằm ở holder nào.
    /// </summary>
    public class CamouflageDataWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Camouflage Data")]
        private static void Open()
        {
            var window = GetWindow<CamouflageDataWindow>("Camouflage Data");
            window.minSize = new Vector2(340, 320);
            window.Show();
        }

        // Holder mặc định 2x4; chỉ dùng khi map chưa có holder nào để đọc sức chứa thật.
        private const int DefaultHolderCapacity = 8;

        private readonly ICamouflageAuthoringService _service = new CamouflageAuthoringService();

        [System.NonSerialized] private MapAuthoringContext _context;
        [System.NonSerialized] private Dictionary<int, int> _camoCounts = new();
        [System.NonSerialized] private int _capacity = DefaultHolderCapacity;
        [System.NonSerialized] private int _starCapacity = -1;
        [System.NonSerialized] private bool _mixedCapacities;

        // Mọi thao tác làm ĐỔI SỐ CONTROL (thêm/bớt dòng, mở/đóng bảng màu) phải hoãn tới Layout pass:
        // IMGUI dựng layout ở pass Layout rồi tái sử dụng cho MouseDown và Repaint, sửa giữa chừng là
        // hai pass đếm ra hai số control khác nhau.
        [System.NonSerialized] private System.Action _pendingAction;

        [System.NonSerialized] private int _openPaletteGroup = -1;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header
        {
            get
            {
                if (_context == null) return "No MapAuthoringContext in the scene.";
                if (_context.CamouflageGroups.Count == 0)
                    return "Chưa có nhóm nào. Đặt camo ball lên map rồi bấm Rebuild from Map.";
                return $"{_context.CamouflageGroups.Count} nhóm màu ngụy trang";
            }
        }

        [PropertyOrder(-90), HorizontalGroup("toolbar")]
        [Button("Rebuild from Map"), GUIColor(0.5f, 0.85f, 0.5f)]
        private void RebuildFromMap() => Defer(() => _service.RebuildGroups(_context));

        [PropertyOrder(-89), HorizontalGroup("toolbar")]
        [Button("Sync All Counts")]
        private void SyncAllCounts() => Defer(() => _service.SyncAllRevealCounts(_context));

        private void Defer(System.Action action)
        {
            _pendingAction = action;
            Repaint();
        }

        [OnInspectorGUI, PropertyOrder(-80)]
        private void DrawGroups()
        {
            if (_context == null) return;

            // Designer sơn/xoá ball ở cửa sổ khác nên số đối chiếu phải tính lại liên tục. Chỉ làm ở
            // Layout pass: một lần mỗi frame, và trước khi vẽ bất kỳ control nào.
            if (Event.current.type == EventType.Layout)
            {
                var pending = _pendingAction;
                _pendingAction = null;
                pending?.Invoke();

                RecomputeCounts();
            }

            var db = _context.ColorConfigDb;
            if (db == null)
            {
                EditorGUILayout.HelpBox("MapAuthoringContext chưa gán ColorConfigDb.", MessageType.Error);
                return;
            }

            if (_mixedCapacities)
            {
                EditorGUILayout.HelpBox(
                    "Map có nhiều sức chứa holder khác nhau — cách chia block bên dưới chỉ là ước lượng " +
                    $"theo {_capacity} ô.", MessageType.Warning);
            }

            foreach (var group in _context.CamouflageGroups)
            {
                if (group != null) DrawGroup(group, db);
            }

            DrawPostRevealTotals(db);
        }

        private void DrawGroup(CamouflageGroupEntry group, ColorConfigDb db)
        {
            GUILayout.Space(8f);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            _camoCounts.TryGetValue(group.camoColorId, out int camoCount);
            int revealCount = group.reveals?.Count ?? 0;

            EditorGUILayout.BeginHorizontal();
            DrawSwatch(db, group.camoColorId, 22f);
            EditorGUILayout.LabelField($"Camo color {group.camoColorId}", EditorStyles.boldLabel,
                GUILayout.Width(130f));

            var previousColor = GUI.color;
            GUI.color = camoCount == revealCount ? previousColor : Color.red;
            EditorGUILayout.LabelField($"balls {camoCount} · entries {revealCount}");
            GUI.color = previousColor;

            if (GUILayout.Button("Sync", GUILayout.Width(50f)))
            {
                int camoColorId = group.camoColorId;
                Defer(() => _service.SyncRevealCount(_context, camoColorId));
            }
            EditorGUILayout.EndHorizontal();

            bool counts = EditorGUILayout.ToggleLeft(
                "Tính là một lần hoàn thành holder (Frozen / GlassRoom)", group.countsAsCompletion);
            if (counts != group.countsAsCompletion)
            {
                Undo.RecordObject(_context, "Edit Camouflage Reveals");
                group.countsAsCompletion = counts;
                EditorUtility.SetDirty(_context);
            }

            DrawRevealList(group, db);

            EditorGUILayout.EndVertical();
        }

        private void DrawRevealList(CamouflageGroupEntry group, ColorConfigDb db)
        {
            if (group.reveals == null || group.reveals.Count == 0)
            {
                EditorGUILayout.LabelField("— hàng đợi rỗng —");
                return;
            }

            GUILayout.Space(4f);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Thứ tự lộ diện", EditorStyles.miniBoldLabel, GUILayout.Width(110f));

            bool paletteOpen = _openPaletteGroup == group.camoColorId;
            if (GUILayout.Button(paletteOpen ? "Cancel" : "Fill all…", GUILayout.Width(90f)))
            {
                int camoColorId = paletteOpen ? -1 : group.camoColorId;
                Defer(() => _openPaletteGroup = camoColorId);
            }
            EditorGUILayout.EndHorizontal();

            if (paletteOpen && MoverColorPalette.Draw(db, -1, out int picked))
            {
                int camoColorId = group.camoColorId;
                int total = group.reveals.Count;
                Defer(() =>
                {
                    _service.FillRange(_context, camoColorId, 0, total, picked);
                    _openPaletteGroup = -1;
                });
            }

            for (int i = 0; i < group.reveals.Count; i++)
            {
                DrawRevealRow(group, i, db);
            }
        }

        private void DrawRevealRow(CamouflageGroupEntry group, int index, ColorConfigDb db)
        {
            group.reveals[index] ??= new BallRevealEntry(group.camoColorId);
            var reveal = group.reveals[index];

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"#{index}", GUILayout.Width(34f));
            DrawSwatch(db, reveal.colorId, 18f);

            int colorId = EditorGUILayout.IntField(reveal.colorId, GUILayout.Width(40f));
            var mechanic = (MechanicType)EditorGUILayout.EnumPopup(reveal.mechanicType, GUILayout.Width(90f));

            // Enum popup liệt kê cả MechanicType không hợp lệ; ép về None thay vì để validator bắt sau.
            if (!IsAllowed(mechanic)) mechanic = reveal.mechanicType;

            if (colorId != reveal.colorId || mechanic != reveal.mechanicType)
            {
                Undo.RecordObject(_context, "Edit Camouflage Reveals");
                reveal.colorId = colorId;
                reveal.mechanicType = mechanic;
                EditorUtility.SetDirty(_context);
            }
            EditorGUILayout.EndHorizontal();
        }

        private static bool IsAllowed(MechanicType type)
        {
            foreach (var allowed in BallRevealEntry.Allowed)
            {
                if (allowed == type) return true;
            }
            return false;
        }

        private void DrawPostRevealTotals(ColorConfigDb db)
        {
            GUILayout.Space(10f);
            EditorGUILayout.LabelField("Post-reveal totals", EditorStyles.boldLabel);

            var totals = _service.ComputePostRevealTotals(_context);
            if (totals.Normal.Count == 0 && totals.Star.Count == 0)
            {
                EditorGUILayout.LabelField("— chưa có ball nào —");
                return;
            }

            // Hai rổ tách hẳn: star ball chỉ vào được Star holder (MoverReceptionValidator chặn theo
            // ExclusiveKey) nên nó không bao giờ gộp nhóm hoàn thành với ball thường cùng màu.
            DrawTotalsSection(db, "Ball thường", totals.Normal, Mathf.Max(1, _capacity));

            if (totals.Star.Count == 0) return;

            if (_starCapacity <= 0)
            {
                EditorGUILayout.HelpBox(
                    "Có star ball sau khi lộ nhưng map không có Star holder nào để chứa chúng.",
                    MessageType.Error);
                DrawTotalsSection(db, "Star ball", totals.Star, 0);
                return;
            }

            DrawTotalsSection(db, "Star ball", totals.Star, _starCapacity);
        }

        private static void DrawTotalsSection(ColorConfigDb db, string title, Dictionary<int, int> totals,
            int required)
        {
            GUILayout.Space(4f);
            EditorGUILayout.LabelField(required > 0 ? $"{title} (bội số {required})" : title,
                EditorStyles.miniBoldLabel);

            if (totals.Count == 0)
            {
                EditorGUILayout.LabelField("— không có —");
                return;
            }

            var colorIds = new List<int>(totals.Keys);
            colorIds.Sort();

            foreach (int colorId in colorIds)
            {
                int total = totals[colorId];
                bool ok = required > 0 && total % required == 0;

                EditorGUILayout.BeginHorizontal();
                DrawSwatch(db, colorId, 16f);
                EditorGUILayout.LabelField($"color {colorId}", GUILayout.Width(70f));

                var previous = GUI.color;
                GUI.color = ok ? previous : Color.red;
                EditorGUILayout.LabelField(required > 0
                    ? $"{total}  {(ok ? "✓" : $"✗ không chia hết cho {required}")}"
                    : $"{total}  ✗");
                GUI.color = previous;
                EditorGUILayout.EndHorizontal();
            }
        }

        private static void DrawSwatch(ColorConfigDb db, int colorId, float size)
        {
            Rect rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
            EditorGUI.DrawRect(rect, new Color(0f, 0f, 0f, 0.6f));

            foreach (var config in db.Configs)
            {
                if (config.colorId != colorId) continue;
                EditorGUI.DrawRect(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f),
                    config.mainColor);
                return;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Refresh();
        }

        private void Refresh()
        {
            EnsureContext();
            RecomputeCounts();
            Repaint();
        }

        private void RecomputeCounts()
        {
            if (_context == null) return;

            _camoCounts = _service.CountCamoBallsByColor(_context);

            int capacity = _service.ResolveHolderCapacity(_context, out _mixedCapacities);
            _capacity = capacity > 0 ? capacity : DefaultHolderCapacity;
            _starCapacity = _service.ResolveStarHolderCapacity(_context);
        }

        private void OnSelectionChange() => Refresh();

        private void EnsureContext()
        {
            if (_context != null) return;
#if UNITY_2023_1_OR_NEWER
            _context = FindFirstObjectByType<MapAuthoringContext>();
#else
            _context = FindObjectOfType<MapAuthoringContext>();
#endif
        }

        public void ReacquireContext()
        {
            _context = null;
            Refresh();
        }
    }
}
