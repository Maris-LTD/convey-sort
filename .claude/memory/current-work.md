---
name: current-work
description: Ball-sort status 2026-11-05 — Epic home-navigation-settings COMPLETE, chuẩn bị booster-streamlining
metadata:
  type: project
---

Status 2026-11-05: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- **Epic `home-navigation-settings` đã COMPLETE (2/2 stories)**:
  - Story 001: Cập nhật thứ tự 3 tab Home (`Leaderboard` -> `Home` -> `Settings`), `HomeTabsGate`, `PageManager`, `BottomTabButton`.
  - Story 002: Tích hợp `SettingsPage : SlidePage` vào page thứ 3 (`PageIds.Settings`), cập nhật nhãn Text bottom bar và kết nối `IFeedbackSettings` (Sound, Music, Haptic, Notification, Version, Privacy).
  - 2026-11-05 (follow-up): Settings content đã được bake trực tiếp vào `OutGameManager.prefab` (nested `Settings.prefab`, bỏ component PopupSettings, ẩn btnClose, wire đủ 6 refs); gỡ `EnsureControlsFromPrefab()` khỏi `SettingsPage.cs`. Dọn prefab về đúng 3 tab: xóa page Shop (nested `Shop.prefab`) khỏi `PageRoot`, xóa entry Shop/Journey trong `PageManager.pages`, xóa tab Shop/Journey khỏi `BottomMenu`, xóa 2 slot `BgMenu` thừa, xóa `LockPanel` placeholder; nhãn tab còn lại: Leaderboard / Home / Settings.
  - Bug "mở Settings lần đầu trống, lần 2 mới thấy": do `SettingsPage.Awake` (chạy ở lần kích hoạt đầu) gọi `RegisterPage` → `PageManager.Adopt` tắt page vì `currentPage` chưa cập nhật. Fix: `SlidePage.IsActivating` + `Adopt` bỏ qua page đang kích hoạt. `BottomTabButton` dùng `Open(..., force: true)` để click tab không bị `PageSwipeGate` nuốt trong entry sequence. Đã verify flow thật Loading→Play: lần mở đầu hiển thị đủ UI.
  - Ghi chú: `SafeArea.prefab` là bản copy legacy (5 tab, còn Shop) không scene nào dùng; nút Settings trên top bar Home (`SettingButton` → `PopupSettings` cũ) vẫn còn, có thể xóa nếu muốn bỏ lối vào trùng.
  - Toàn bộ test suite 428/428 tests PASS (`unity-harness tests`).
  - `unity-harness smoke`: PASS (0 errors).

Các Epic tiếp theo theo lộ trình:
1. `booster-streamlining`: Tắt 2 booster (undo và shuffle), chỉ giữ lại add slot và remove color.
2. `outgame-ui-leaderboard`: Thiết kế lại UI Outgame, logic leaderboard.
3. `ingame-ui-redesign`: Thiết kế lại UI Ingame.
4. `gameflow-popups-redesign`: Thiết kế lại UI các popup flow games.
5. `daily-reward-system`: Tính năng daily reward (điểm danh hàng ngày).
6. `daily-tasks-system`: Tính năng daily tasks (nhiệm vụ hàng ngày).

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
