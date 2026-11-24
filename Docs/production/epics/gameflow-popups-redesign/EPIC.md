# Epic: Thiết kế lại UI Các Popup Game Flow

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/0 Projects/Scripts/Popups/`, `Assets/0 Projects/Scenes/`
> **Status**: Complete
> **Stories**: 4 — see table

## Overview

Thiết kế lại toàn bộ visual và cấu trúc của các popup trong luồng chơi cốt lõi bằng cách nối các component prefab từ `Assets/0 Projects/UIKit/Prefabs/` (`Popup_Base_Styled`, `Button_Primary_*`, `Button_Ad_CTA`, `Control_Setting_Row`, `Progress_Feature_Bar`, `HUD_Resource_Coin`, `HUD_Lives`) vào các prefab popup hiện có theo Penpot (`Screen - Win Game`, `Screen - Lose Game`, `Screen - Lose Game Final`, `Screen - Booster Popup`, `Screen - Settings Popup`, `Screen - Confirm Exit`, `Screen - Lives Popup`, `Screen - Out of Lives`, `Screen - Watch Ad Coins`).

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Thiết kế lại hệ thống Popup uGUI theo bộ art mới | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Victory Popup mới hiển thị chúc mừng, hiệu ứng sao/tiền, nút Next Level hoạt động mượt mà | n/a |
| AC-2 | Lose / Continue Popup mới hiển thị lựa chọn hồi sinh/thêm lượt bằng ad/coin rõ ràng | n/a |
| AC-3 | Pause Popup mới cho phép bật/tắt âm thanh, tiếp tục chơi hoặc thoát về Home an toàn | n/a |

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Nối UIKit Victory Popup (Screen - Win Game) | UI | Complete | N/A |
| 002 | Nối UIKit Lose & Continue Popups (Screen - Lose Game & Final) | UI | Complete | N/A |
| 003 | Nối UIKit Pause & Confirm Exit Popups (Settings & Confirm Exit) | UI | Complete | N/A |
| 004 | Nối UIKit Lives, Booster & Watch Ad Coins Popups | UI | Complete | N/A |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Các popup mở/đóng đúng animation, không chặn luồng game, không lỗi console.
- `unity-harness all` passes.

## Next Step

Run `game-tasks gameflow-popups-redesign` to break this epic into implementable stories.

