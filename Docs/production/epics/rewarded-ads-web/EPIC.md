# Epic: Rewarded Ads on Web

> **Layer**: Feature
> **GDD**: none yet (scope từ concept: MVP #3 + liveops mới booster-by-ad)
> **Code area**: `Assets/Modules/Ads/Backends/`, `Assets/0 Projects/Scripts/Adapter/AdsComposition.cs`
> **Status**: Blocked
> **Stories**: Not yet created — CHẶN bởi quyết định ad provider (Poki vs CrazyGames SDK), owner: user
> **Blocked on**: spike ad SDK web + tài khoản portal dev (user tự đăng ký)

## Overview

Mọi rewarded-ad/continue đang chạy `MockAdsBackend`. Epic này (a) spike tích hợp SDK portal thật 1–2 ngày, (b) hiện thực `IAdsBackend` cho provider đã chọn, (c) gắn vào 2 điểm dùng ad hiện hữu: continue sau thua (`CoinContinue`/rewarded, `GameFlowConfig.cs:21`) và mua booster (`BuyBoosterPopup`). Không vào Sprint 0.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | ADR "Web ad SDK" sau spike — engine risk MEDIUM (WebGL plugin interop, no threads) |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | `IAdsBackend` mới cho provider, test được với mock transport | n/a |
| AC-2 | Continue-by-ad và booster-by-ad chạy trên build web thật | n/a |
| AC-3 | Fallback khi bị chặn ad (break) — không kẹt Pillar 3 | n/a |

## Definition of Done

This epic is complete when:
- Provider được user chốt, spike report commit; stories đóng bằng `game-done`.
- Test EditMode cho backend mới trong `Games.Modules.Ads.Tests`.
- Gap: cần build web để verify — phụ thuộc epic `webgl-build-budget`.

## Next Step

Unblock: user chạy spike ad SDK (cần tài khoản Poki/CrazyGames dev), rồi `game-tasks rewarded-ads-web`.
