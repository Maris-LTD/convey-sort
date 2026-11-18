# Epic: Thiết kế lại UI Ingame

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/0 Projects/Scripts/Gameplay/InGameUI/`, `Assets/0 Projects/Scenes/Play.unity`
> **Status**: Complete
> **Stories**: 3 — see table

## Overview

Thiết kế lại toàn bộ giao diện Ingame trong màn chơi bằng cách nối các component prefab từ `Assets/0 Projects/UIKit/Prefabs/` (`Button_Icon_Settings`, `Booster_Button`, `ListFrame04_Demo_f_Blue/Yellow`) vào `InGameCanvas.prefab` theo `Screen - Ingame` & `Screen - Ingame Boosters` trên Penpot, tối ưu không gian cho các ống nghiệm ball sort.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Cải tiến UI Ingame tối ưu cho WebGL canvas và màn hình đa tỉ lệ | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Top bar Ingame mới đẹp mắt, hiển thị Level rõ ràng, nút Pause dễ chạm | n/a |
| AC-2 | Bố cục thanh booster cân đối, dễ nhìn, hiển thị số lượng booster còn lại | n/a |
| AC-3 | Không che khuất khu vực ống nghiệm chứa bóng trên các độ phân giải khác nhau | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Ingame UI mới hiển thị chuẩn xác, không lỗi anchor/scaling.
- `unity-harness all` passes.

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Nối UIKit Top Bar Ingame (Level Pill & Settings Button)](story-001-ingame-top-bar.md) | UI | Complete | N/A |
| 002 | [Nối UIKit Booster Button Prefab vào Thanh Booster Đáy Màn Hình](story-002-ingame-booster-bar.md) | UI | Complete | N/A |
| 003 | [Kiểm tra Bố cục Ingame Đa Độ Phân Giải & Vùng Ống Nghiệm 3D](story-003-ingame-multi-res-layout.md) | UI | Complete | N/A |

## Next Step

Run `game-readiness Docs/production/epics/ingame-ui-redesign/story-001-ingame-top-bar.md` then `game-dev`.

