# Epic: WebGL Build & Budget Gates

> **Layer**: Foundation
> **GDD**: none yet (scope từ `Docs/design/gdd/game-concept.md` MVP #1)
> **Code area**: `ProjectSettings/` (WebGL), build tooling mới (chưa có), `Assets/0 Projects/Scripts/Gameplay/Camera/`, `PostProcessingManager`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks webgl-build-budget`

## Overview

Chưa có build script/output WebGL nào trong repo. Epic dựng pipeline build lặp lại được + bộ gate đo được theo budget đã chốt (studio config: 60fps, 100 draw calls, 1024MB, load <10s cold) đo trên đúng 3 band Lv1/Lv150/Lv300 như MVP doc định nghĩa, kèm cách ghi kết quả để tái lập (lệnh + thiết bị + build target).

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | chọn flow build (scripted build vs Editor manual) là ADR ứng viên | MEDIUM (WebGL-specific) |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Lệnh/một-click build WebGL tái lập được, output size ghi log | n/a |
| AC-2 | Đo load<10s từ cold request tới input được, trên build thật | n/a |
| AC-3 | Đo fps + max draw call 60s Frame Debugger tại Lv1/Lv150/Lv300; vượt gate → có follow-up story | n/a |
| AC-4 | Memory ≤1024MB profile | n/a |
| AC-5 | Kết quả đo lưu `Docs/production/qa/evidence/` kèm lệnh đo | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- AC-1..AC-5 verified; báo cáo baseline perf được commit cùng doc.
- `unity-harness all` passes (Editor-side; build-side có checklist riêng).
- Gap: chưa có asmdef test cho gameplay; measure automation có thể manual ở sprint đầu (ghi rõ).

## Next Step

Run `game-tasks webgl-build-budget` to break this epic into implementable stories.
