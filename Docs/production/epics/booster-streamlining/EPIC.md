# Epic: Tinh giản Hệ thống Booster (Giữ AddSlot & RemoveColor)

> **Layer**: Core
> **GDD**: none yet
> **Code area**: `Assets/0 Projects/Scripts/Gameplay/Boosters/`, `Assets/0 Projects/Scripts/Gameplay/InGameUI/`, `Assets/0 Projects/Scripts/Adapter/`
> **Status**: Complete
> **Stories**: 3 — see table

## Overview

Tinh giản hệ thống booster ingame: tắt bỏ 2 booster Undo và Shuffle; chỉ giữ lại 2 booster hữu ích là AddSlot (thêm ống nghiệm trống) và RemoveColor (xóa 1 màu bóng hoàn chỉnh). Giao diện Ingame chỉ còn hiển thị 2 nút booster tương ứng.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Tắt Undo & Shuffle trong code và UI, chỉ active AddSlot & RemoveColor | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Ingame UI thanh booster chỉ hiển thị 2 nút: AddSlot và RemoveColor; Undo và Shuffle bị ẩn hoàn toàn | n/a |
| AC-2 | Mở khóa và sử dụng AddSlot và RemoveColor bình thường qua coin hoặc rewarded ad mock | n/a |
| AC-3 | Không phát sinh lỗi NullReference hoặc lỗi event từ các handler của Undo/Shuffle đã tắt | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Thanh booster hiển thị chuẩn 2 nút, chức năng booster hoạt động ổn định.
- `unity-harness all` passes.

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Vô hiệu hóa Undo & Shuffle ở tầng booster logic](story-001-disable-undo-shuffle-logic.md) | Logic | Complete | N/A |
| 002 | [Booster bar chỉ còn AddSlot & RemoveColor, tutorial level 4/8 không chặn](story-002-booster-bar-two-buttons.md) | UI | Complete | N/A |
| 003 | [Xác thực mua, mở khóa và sử dụng AddSlot & RemoveColor](story-003-verify-remaining-boosters.md) | Integration | Complete | N/A |

## Next Step

Epic `booster-streamlining` đã hoàn tất (3/3 stories Complete). Chuyển sang epic tiếp theo.

