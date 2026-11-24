# Story 002: Nối UIKit Screen - Home & Bottom Navigation

> **Epic**: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Home`
**Requirement**: `AC-2`

**ADR Governing Implementation**: N/A — chưa có ADR cho Presentation UI
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/` (OutGame & Home UI controllers)
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Scenes/Home.unity`, `Assets/Prefabs/OutGame/HomePage.prefab`, `Assets/Prefabs/OutGame/BottomMenu.prefab`, `Assets/Prefabs/OutGame/LevelChain.prefab`, `Assets/Prefabs/OutGame/MainLevel.prefab`, `Assets/Prefabs/OutGame/TabButton.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Resource_Coin.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Lives.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/Nav_Bottom_Navbar.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Play_Button.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Level_Chain.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Level_Node.prefab`

## Acceptance Criteria

*From `Docs/production/epics/outgame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `HomePage.prefab` (và scene `Home.unity`) nối nested prefab `HUD_Resource_Coin.prefab` và `HUD_Lives.prefab` vào thanh Top HUD, cập nhật đúng số coin/mạng và giữ nguyên sự kiện bấm mở popup tương ứng.
- [x] Nút Play trung tâm sử dụng `Play_Button.prefab` với đầy đủ 3 trạng thái độ khó (Normal / Hard / SuperHard) và chuỗi màn chơi dùng `Level_Chain.prefab` / `Level_Node.prefab`, hiển thị đúng level hiện tại.
- [x] `BottomMenu.prefab` / `TabButton.prefab` sử dụng nested prefab `Nav_Bottom_Navbar.prefab`, chuyển đổi 3 tab Home / Leaderboard / Shop (hoặc các tab hiện hành) đúng trạng thái active/inactive.
- [x] Bố cục `Screen - Home` hiển thị cân đối trong `SafeArea`, không chồng lấn ở 3 độ phân giải `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ liên kết nested prefab UIKit cho tất cả các component gắn vào `HomePage.prefab` và `BottomMenu.prefab`. Kiểm tra lại các nút entry LiveOps (`DailyRewardButton`, `DailyTasksButton`) không bị che khuất bởi HUD hoặc `Nav_Bottom_Navbar`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 003: Popup Settings & Profile.
- Story 004: Màn hình Leaderboard.
- Story 005: Popup Daily Reward & Daily Tasks.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-002-uikit-home-screen/01-home.png`

**Evidence**: [x] Verified on Play Mode (`01-home.png`, `01-home-1080x1920.png`, `01-home-1536x2048.png`)

## Dependencies

- Depends on: Story 001
- Unlocks: Story 003, Story 004, Story 005
