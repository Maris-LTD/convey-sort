---
name: current-work
description: Ball-sort status 2026-11-05 — Story 001 Home Navigation 3 Tabs COMPLETE, chuẩn bị Story 002
metadata:
  type: project
---

Status 2026-11-05: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- Đã tạo 7 Epics mới theo chỉ thị user:
  1. `home-navigation-settings` (Đang triển khai - Story 001 COMPLETE, chuẩn bị Story 002)
  2. `booster-streamlining`
  3. `outgame-ui-leaderboard`
  4. `ingame-ui-redesign`
  5. `gameflow-popups-redesign`
  6. `daily-reward-system`
  7. `daily-tasks-system`

## Tiến độ Epic `home-navigation-settings`:
- [x] **Story 001: Cập nhật thứ tự 3 tab Home (Leaderboard -> Home -> Settings) và logic Gate**:
  - `PageIds.Settings = "Settings"` được định nghĩa trong `PageIds.cs`.
  - `HomeTabsGate`: cấu hình `ActiveTabOrder` = { Leaderboard, Home, Settings }; `IsTabEnabled` chỉ bật đúng 3 tab này.
  - `BottomTabButton` & `PageManager`: hỗ trợ tương thích ngược `pageType` (0->Home, 1->Leaderboard, 2->Settings) và điều hướng 3 tab mượt mà.
  - Unit tests `HomeTabsGateTests`: 6/6 tests PASS. Toàn bộ test suite 424/424 PASS (`unity-harness tests`).
  - `unity-harness smoke`: PASS 100% (target scene Play, 0 console errors, 0 missing scripts).
- [ ] **Story 002: Tích hợp trang Settings vào tab thứ 3 trên Home**: Sẵn sàng triển khai.

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
