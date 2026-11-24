# Epic: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/Prefabs/OutGame/`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/`, `Assets/Modules/Leaderboard/Prefabs/`, `Assets/Modules/DailyReward/Resources/DailyReward/`, `Assets/Modules/DailyTasks/Resources/DailyTasks/`
> **Status**: Complete
> **Stories**: 5 — see table

## Overview

Nối các component prefab chuẩn hóa từ `Assets/0 Projects/UIKit/Prefabs/` vào toàn bộ màn hình Outgame & LiveOps đang có sẵn theo thiết kế trên Penpot (`Screen - Loading`, `Screen - Home`, `Screen - Settings`, `Screen - Profile`, `Screen - Leaderboard`, `Screen - Daily Reward Popup`, `Screen - Daily Tasks Popup`), giữ liên kết nested prefab và đảm bảo script C# hoạt động đúng trên đa độ phân giải.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Nối UIKit nested prefabs vào prefab Outgame/LiveOps hiện có | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | `Screen - Loading` dùng `Progress_Loading_Bar` và `LilitaOne-Regular SDF` | n/a |
| AC-2 | `Screen - Home` nối `HUD_Resource_Coin`, `HUD_Lives`, `Play_Button` (3 trạng thái), `Level_Chain`/`Level_Node`, `Nav_Bottom_Navbar` | n/a |
| AC-3 | `Screen - Settings` & `Screen - Profile` nối `Popup_Base_Styled`, `Control_Setting_Row`, `Control_Toggle`, `HUD_Avatar_Frame`, `Control_Input_Field` | n/a |
| AC-4 | `Screen - Leaderboard` nối `Leaderboard_Tab_Switch`, `Leaderboard_Rank_Row`, `Leaderboard_My_Row` | n/a |
| AC-5 | `Screen - Daily Reward Popup` & `Screen - Daily Tasks Popup` nối `Popup_Base_Styled`, `Card_Daily_Reward_Slot*`, `Card_Daily_Task_Row`, `Button_Ad_CTA` | n/a |

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Nối UIKit Screen - Loading | UI | Complete | N/A |
| 002 | Nối UIKit Screen - Home & Bottom Navigation | UI | Complete | N/A |
| 003 | Nối UIKit Screen - Settings & Profile | UI | Complete | N/A |
| 004 | Nối UIKit Screen - Leaderboard | UI | Complete | N/A |
| 005 | Nối UIKit Screen - Daily Reward & Daily Tasks Popups | UI | Complete | N/A |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Toàn bộ màn Outgame & LiveOps hiển thị khớp Penpot ở `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.
- `unity-harness all` passes.

## Next Step

Run `game-tasks outgame-ui-redesign` to break this epic into implementable stories.
