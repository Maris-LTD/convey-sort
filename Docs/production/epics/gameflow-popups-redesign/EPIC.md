# Epic: Thiết kế lại UI Các Popup Game Flow

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/0 Projects/Scripts/Popups/`, `Assets/0 Projects/Scenes/`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks gameflow-popups-redesign`

## Overview

Thiết kế lại toàn bộ visual và animation của các popup trong luồng chơi cốt lõi: Victory Popup (hoàn thành màn chơi, nhận thưởng coin), Lose/Continue Popup (hết lượt/không còn nước đi, thêm ống bằng ad/coin), Pause/Settings Popup trong trận.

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

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Các popup mở/đóng đúng animation, không chặn luồng game, không lỗi console.
- `unity-harness all` passes.

## Next Step

Run `game-tasks gameflow-popups-redesign` to break this epic into implementable stories.

