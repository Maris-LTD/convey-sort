# Epic: Thiết kế lại UI Ingame

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/0 Projects/Scripts/Gameplay/InGameUI/`, `Assets/0 Projects/Scenes/Play.unity`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks ingame-ui-redesign`

## Overview

Thiết kế lại toàn bộ giao diện Ingame trong màn chơi: Top bar (Level text, nút Pause/Settings, hiển thị số lượt đi hoặc thời gian nếu có), căn chỉnh vị trí thanh booster ở đáy màn hình, tối ưu không gian cho các ống nghiệm ball sort.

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

## Next Step

Run `game-tasks ingame-ui-redesign` to break this epic into implementable stories.

