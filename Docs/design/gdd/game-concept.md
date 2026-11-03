# Game Concept: Ball Sort 3D (SheepSort)

*Created: 2026-11-03*
*Status: Approved (review 2026-11-03: round 1–2 NEEDS REVISION → round 3 APPROVED → round 4 NEEDS REVISION (blocker liveops) → round 5 APPROVED; reviewer độc lập mỗi round)*
*Gates: CD-PILLARS skipped (lean) · AD-CONCEPT-VISUAL skipped (lean) · TD-FEASIBILITY skipped (lean) · PR-SCOPE skipped (lean)*
*Doc viết ngược từ code hiện có (~1.800 file .cs toàn dự án, trong đó 493 thuộc `Assets/0 Projects`), commit `d4198e67`; số liệu dẫn chiếu file trong repo.*
*Revised 2026-11-03 theo review `Docs/design/gdd/reviews/game-concept-review-2026-11-03.md`.*

## Elevator Pitch
> Một game puzzle sắp xếp bi 3D nơi bạn **chạm** để thả bi xuống băng chuyền và chọn ống đích — mọi level đều có đường thoát, mọi lần thua đều đi tiếp được ngay.

## Core Identity
| Aspect | Detail |
|---|---|
| **Genre** | Casual puzzle — ball sort / sorting arcade |
| **Platform** | WebGL (chốt tại game-setup 2026-11-03) |
| **Target Audience** | Xem Target Player Profile |
| **Player Count** | Single-player (leaderboard thụ động) |
| **Session Length** | 10–30 phút (level 1–3 phút, continue không phạt thời gian) |
| **Monetization** | Rewarded ads + coin economy (F2P); backend Ads/Iap hiện là Mock |
| **Estimated Scope** | Medium (2–3 tháng, team 1–2 người) — khớp dòng Full Vision dưới |
| **Comparable Titles** | Ball Sort Puzzle (JustDice), Sort Race 3D,羊了个羊/Sheep Sort (meta casual) |

## Core Fantasy
Cảm giác "mình đang sắp lại thế giới đang hỗn loạn" — mỗi chạm kéo một viên bi khỏi đám đông hỗn tạp và băng chuyền đưa nó về đúng chỗ; đến một lúc mọi thứ tự về đúng vị trí mà không cần cố. Không có áp lực thời gian, không có hình phạt: đây là nơi thư giãn có mục đích.

## Unique Hook
**Like ball-sort puzzle, and also a conveyor puzzle** — bi không bay trực tiếp giữa hai ống mà rơi xuống **road/spline** (`PathTrack`), chạy dọc đường và **tự nhảy vào ống hợp lệ đầu tiên** mà nó đi qua (`HolderReceiveScanner` + `MoverReceptionValidator.CanReceive`). Điều này tạo: (1) trạng thái "road đầy" như resource phải quản lý, (2) thua kiểu `no_move` thay vì bí vô hạn, (3) **GuaranteedWin** — hệ thống tự phát hết nước thắng và trình diễn màn về đích. Hook chạm trực tiếp core fantasy "mọi thứ tự về đúng chỗ".

## Player Experience Analysis (MDA)
### Target Aesthetics
| Aesthetic | Priority | How we deliver it |
|---|---|---|
| Sensation | 1 | Bi 3D mọng, squash-stretch, âm xác nhận khi ống hoàn thành, auto-release bóng bay lên |
| Submission | 2 | One-more-level: level 1–3 phút, thua có continue ngay, coin/life dễ hồi |
| Challenge | 3 | 12 mechanic có nội dung level, tăng dần (Hidden Lv5 → Camouflage Lv290; Chained mới có trong code), phân nhánh Normal/Hard/SuperHard |
| Fellowship | N/A | — |
| Narrative | N/A | — |
| Discovery | 4 | Mechanics mới xuất hiện khi đo từ level data: Hidden Lv5, SameColor Lv20, GlassRoom Lv30, Locked Lv60, Frozen Lv110, Camouflage Lv290 |
| Expression | N/A | — |
| Fantasy | 5 | "Máy sắp xếp vận hành trơn tru" qua conveyor + light/warning system |

### Key Dynamics
- Người chơi **dành đường băng chuyền làm tài nguyên**: nhịn bi "đang cần" để không tắc road.
- Người chơi **mua booster như bảo hiểm**, dùng khi tự tin sai nước chứ không spam.
- Continue bằng ad được chấp nhận như một phần loop, không bị coi là thua thật.

### Core Mechanics
1. Chạm-để-thả: bi đỉnh ống rơi xuống road, chạy theo spline và **tự nhảy vào ống đầu tiên đủ điều kiện** gặp trên đường (màu khớp/ổ trống/đúng chìa — `HolderReceiveScanner.cs`, `MoverReceptionValidator.CanReceive`); người chơi quyết định bằng *timing* và *bức tranh màu*, không bằng chạm đích.
2. Điều kiện thắng holder (1 màu đầy ống) + thắng level (`HolderCompletion`).
3. lose `no_move` + continue mở ống +4/+2 (`LoseConditionEvaluator`, `LevelSessionAdapter`).
4. Booster economy: Undo/Shuffle/AddSlot/Remove Color (`GameConfigAdapter.cs:43–81`).
5. Meta rewards đổ về vòng coin/life/booster (`RewardGranter`, DailyBonus/MagicStreak/Journey/Chest/BattlePass).

## Player Motivation Profile
| Need | How this game satisfies it | Strength |
|---|---|---|
| Autonomy | Chọn nước, chọn booster, chọn continue-by-ad hay coin; không có timer | Supporting |
| Competence | 303 level + 12 mechanic có nội dung, tăng độ khó; GuaranteedWin cho thấy "mình đã đúng" | Core |
| Relatedness | Leaderboard thụ động, streak hàng ngày | Minimal |

### Player Type Appeal
- [x] Achievers (completionist casual) — how: band level, star 2×6, difficulty frame Hard/SuperHard, sưu tập qua Chest/Journey.
- [ ] Explorers — secondary: mechanic mới mỗi band; không có hidden content ngoài level kế tiếp.
- [ ] Socializers — không đáng kể.
- [ ] Competitors — leaderboard thụ động, không trực tiếp.

### Flow State Design
- **Onboarding curve**: Lv1–9 tutorial mềm (2→7 màu ở Lv9), mỗi mechanic mới ra ở level "lẻ" với số bi ít. Lưu ý: flag `LevelsReady` đang hard-code `true` (`LevelSessionAdapter.cs:47`) — cơ chế "chờ levels sẵn sàng" chưa hoạt động.
- **Difficulty scaling**: số màu/ống 2→12, mechanic xếp lớp theo `levelType`; LevelBalance re-shuffle layout theo phân khúc người chơi.
- **Feedback clarity**: coin ×20/×60/×100 theo độ khó, frame màu theo levelType, ống hoàn thành tự giải phóng.
- **Recovery from failure**: educational-nhẹ: road đầy → continue +4 ống, không trừ life khi continue; life chỉ mất khi bắt đầu level.

## Core Loop
### Moment-to-Moment (30 giây)
Chạm bi đỉnh ống → bi rơi xuống road và chạy theo spline → khi đi qua ống **đủ điều kiện nhận** (màu/ổ trống/chìa — `HolderReceiveScanner` quét các cửa sổ nhận theo thứ tự gặp trên đường), bi tự nhảy vào — không cần chạm lần hai. Người chơi quyết định bằng việc chọn bi nào thả lúc nào. Mỗi chạm thấy tiến độ tức thì; tắc road tạo nhịp "phải tính nước khác".
### Short-Term (5-15 phút)
Win level → nhận coin → (mua booster / refill life) → level kế; thua → continue ad/900 coin → thắng trở lại. "One more run" nằm ở chu kỳ thua-tại-thắng-ngay này.
### Session-Level (10–30 phút)
5–15 level + 1 lần mở DailyBonus/streak (các module này sẽ flag OFF sau MVP — hook tương lai là Daily Tasks/Daily Reward); điểm dừng tự nhiên hết life hoặc hết band level; hook quay lại: streak ngày và level mới chưa lộ mechanic.
### Long-Term Progression
303 level đóng gói thực tế (file 1–303). **BUG xác nhận bằng code 2026-11-03** (user chốt hướng "ghi bug + story sửa"): id 304–314 khai báo trong `MaxBundledLevels=314` nhưng thiếu file, `LevelLoader.ToPlayablePosition` KHÔNG skip (`LevelLoader.cs:20–33`) → `GameplayBoostrap` log lỗi, không dựng board (`GameplayBoostrap.cs:160–164`): người chơi tới Lv304 là dead-end mềm; hash-loop >314 rút id trong pool 20–314 cũng có xác suất trúng id thiếu → cùng lỗi. File mồ côi ngoài dãy: `0.txt, 340–344, 360, 374` + 3 file hard-variant `(s.hardlv01/02, "(not named s.hard level)")` — Chained (type 13) chỉ có trong `340–343`; `344` không chứa mechanic nào; band bị cut (Open Question). Tăng trưởng: số mechanic thuần thục, coin tích lũy, chiều dài streak. "Done" = cá nhân, không có ending.
### Retention Hooks
- **Curiosity**: mechanic tiếp theo xuất hiện khi nào (Camouflage, Chained về sau).
- **Investment**: streak/DailyBonus/Journey progress không muốn đứt (các module này sẽ TẮT theo quyết định 2026-11-03; hook thay thế = Daily Tasks + Daily Reward mới).
- **Social**: leaderboard (thụ động, yếu — bản mới thuộc liveops mới, cần backend).
- **Mastery**: frame Hard/SuperHard, speed bi 7.0–8.0 (8.0 là default `LevelData.cs:21`) tăng nhẹ.

## Game Pillars
### Pillar 1: Mỗi chạm là tiến độ
Thao tác một chạm, không kéo-thả phức tạp; phản hồi tức thì sau mỗi chạm.
*Design test*: cơ chế mới đòi fine-manipulation (kéo, giữ, swipe hướng) → loại hoặc đổi thành chạm.
### Pillar 2: Hỗn loạn đọc được
Mọi thông tin ẩn (Hidden, Camouflage, GlassRoom) phải suy luận hợp lý được từ những gì đã lộ.
*Design test*: người chơi thua vì thông tin không thể đoán → bỏ hoặc redesign mechanic đó.
### Pillar 3: Không có đường cụt không cửa thoát
Mọi trạng thái **không chơi tiếp được** (thua, kẹt, hoặc level không khởi động được như bug Lv304) phải có ít nhất một cách đi tiếp miễn phí hoặc sửa dứt điểm trong MVP.
*Design test*: thêm fail state mới phải kèm route tiếp tục không tốn tiền thật; mọi id level trong phạm vi khai báo phải dựng được board.
### Pillar 4: Meta đổ về board
Mọi thưởng (daily, streak, pass, chest) chỉ tiêu trong core loop (coin/life/booster).
*Design test*: tính năng meta giữ người chơi ngoài màn puzzle → cắt hoặc đổi phần thưởng về vòng coin.
### Pillar 5: 3D mọng, web nhẹ
Juice 3D + post-processing nhưng tôn trọng budget WebGL (60fps, 100 draw calls, 1024MB, không threads).
*Design test*: hiệu ứng/asset mới phải qua đo budget trước khi merge.

### Anti-Pillars
- **NOT đố áp lực thời gian/phản xạ**: phá Pillar 1 và fantasy thư giãn.
- **NOT PvP trực tiếp**: phá Pillar 4 (meta phải phục vụ puzzle, không so kèo).
- **NOT pay-to-win chặn tiến trình**: phá Pillar 3; luôn còn đường ad miễn phí.
- **NOT dark pattern giấu thông tin không đoán được**: phá Pillar 2.

## Visual Identity Anchor
- **Direction**: 3D mọng casual (jelly-3D) — kế thừa art hiện có, là chuẩn cho đợt reskin.
- **Visual rule**: "mọi vật thể như làm bằng thạch — va chạm là squash-stretch, dừng là nảy nhẹ."
- **Supporting principles**:
  1. Board là nhân vật chính — nền tối giản, không chi tiết cạnh khu bi (test: screenshot thumbnail mà không đọc được bi nào màu gì là sai).
  2. Màu bi là hệ ký hiệu, không phải trang trí — 12 màu phân biệt cao cả khi colorblind-check (test: thêm màu mới phải qua bảng đối chiếu tương phản).
  3. UI tròn, vui, chữ dày (FREDOKA/Lilita One) — không góc nhọn, không viền kim loại (test: popup mới dùng chung bộ radius + shadow hiện hành).
- **Color philosophy**: pastel bão hòa cao cho bi trên nền trung tính tối dần theo độ khó; vàng = coin/thưởng, đỏ = cảnh báo tắc đường, xanh lá = xác nhận hoàn thành.

## Inspiration and References
| Reference | What we take | What we do differently | Why it matters |
|---|---|---|---|
| Ball Sort Puzzle (JustDice) | Thể loại, pacing, meta coin/life | Road/spline + continue-by-ad thay vì bí vô hạn | Chứng minh audience đại chúng |
| Sort Race 3D | Cảm giác conveyor, juice 3D | Puzzle suy luận thay vì arcade race | chuẩn "sensation" cho web |
| 羊了个羊 (Sheep) | Meta streak/daily, dễ chơi khó master | Không punitive-fail (Sheep thua là mất trắng) | Meta casual giữ chân trên web portal |

**Non-game inspirations**: dây chuyền sắp xếp tự động trong phim tài liệu sản xuất (nhịp "tự về đúng chỗ").

## Target Player Profile
| Attribute | Detail |
|---|---|
| Age range | 25–55 |
| Gaming experience | Casual |
| Time availability | Phiên 10–30 phút, chờ/khe giờ trên trình duyệt |
| Platform preference | Web portal desktop/mobile browser (WebGL) |
| Current games they play | Ball Sort Puzzle, block/slot puzzle, solitaire web |
| What they look for | Thư giãn không áp lực, tiến độ liên tục, không cài đặt |
| What would turn them away | Ads interstitial nặng không rewarded, load >10s, UI tiếng lạ, bắt đăng ký |

## Technical Considerations
| Consideration | Assessment |
|---|---|
| **Engine** | Unity 6000.3.11f1 (risk tri thức HIGH — luôn check `unity-reference`) |
| **Render pipeline** | URP 17.3.0 |
| **Performance budget** | 60fps, 100 draw calls, 1024MB, WebGL không threads |
| **Key technical challenges** | Build size WebGL (303 file level gzip trong Resources); chưa có ad SDK web (Mock Ads/Iap); đo draw call với post-processing hiện tại; **bug dead-end Lv304**: id 304–314 thiếu file, loader không skip (`LevelLoader.cs:20–33`) — MVP có story sửa |
| **Art style** | 3D stylized (mesh ball/tube FBX, camera perspective, URP post-fx) |
| **Art pipeline complexity** | Medium (asset 3D có sẵn; reskin cần model/texture mới theo Anchor) |
| **Audio needs** | Moderate (Sensation priority 1 — cần bộ click/thành công/continue) |
| **Networking** | Hiện không có; **Leaderboard trong liveops mới (chốt 2026-11-03) cần backend nhẹ** — chọn solution (portal SDK có sẵn leaderboard? tự build?) ở `game-systems`; Daily Tasks/Daily Reward có thể pure-client |
| **Content volume** | 303 level (file 1–303; id 304–314 khai nhưng thiếu file), hash-loop từ >314, 12 mechanic có nội dung + Chained đang ngủ, 4 boosters |
| **Procedural systems** | LevelBalance re-shuffle theo segment; hash-loop level >314 — giữ hay đóng, quyết ở OQ#4 (owner: user, sau playtest segment cuối) |

## Risks and Open Questions
### Design Risks
- Road/spline làm game **khác** ball-sort quen thuộc — người chơi tìm "Ball Sort" trên portal có thể thấy lạ 3 level đầu.
- GuaranteedWin tự diễn có thể cảm giác "game tự chơi" nếu người chơi để ý sớm (đo ở playtest).
- ~~Liveops cũ chưa kiểm trên web~~ **đã chốt 2026-11-03**: tắt toàn bộ; hướng mới Daily Tasks + Daily Reward + Leaderboard + booster-mở-khoá-by-ad/coin. Rủi ro còn lại: 4 tính năng mới đều **chưa có trong code** và Leaderboard cần backend — scope thật phải estimate ở `game-tasks`, đừng mặc định "sửa chút là xong".

### Technical Risks
- Không có ad SDK web → mọi rewarded-ad/continue đang chạy Mock; phải chốt nhà cung cấp (Poki SDK / CrazyGames SDK) trước khi làm liveops.
- Gameplay nằm trong Assembly-CSharp (không asmdef) → không test được từ assembly ngoài; tách asmdef là việc của giai đoạn architecture.
- Feasibility **not assessed** (TD-FEASIBILITY skipped at lean).

### Market Risks
- Thể loại ball-sort bão hòa trên web; khác biệt hóa dựa vào conveyor hook + reskin, chưa kiểm chứng CTR/retention trên portal.
- **Rủi ro tên/marks**: tên nội bộ "SheepSort" + tham chiếu 羊了个羊/Sheep-Game — nếu publish portal, tên và art phải tránh gợi nhớ trực tiếp IP người khác (check trước khi reskin chốt).

### Scope Risks
- ~~Danh sách liveops mơ hồ~~ **đã chốt 2026-11-03** (tắt hết, làm mới: Daily Tasks/Daily Reward/Leaderboard/booster-by-ad+coin) — việc còn lại là spec + estimate 4 tính năng mới, nằm ở `game-systems`→`game-tasks`.
- Reskin toàn bộ 303 level + asset 3D mới là phần lớn 2–3 tháng ước lượng; tier Vertical Slice đã gồm reskin 1 band — nếu timebox trượt, hạ tầng còn lại (Alpha/Full Vision) chứ không phải MVP.

### Open Questions
- **BUG (user chốt 2026-11-03: ghi bug + story sửa)**: id 304–314 thiếu file, `LevelLoader.ToPlayablePosition` không skip → dead-end mềm tại Lv304 và hash-loop có xác suất rút id thiếu. Story MVP: hạ `MaxBundledLevels` về số file thật HOẶC thêm skip an toàn.
- File mồ côi `0.txt, 340–344, 360, 374` + 3 hard-variant — Chained (type 13) chỉ trong `340–343` (344 rỗng mechanic): band level bị cut? owner: user; phương án: phục hồi làm content Lv304+ hay bỏ vĩnh viễn. Không chặn MVP.
- ~~Danh sách liveops web~~ **ĐÃ CHỐT 2026-11-03 (user)**: TẮT TOÀN BỘ module liveops cũ; liveops mới = **Daily Tasks + Daily Reward + Leaderboard** + **booster mở khoá bằng rewarded ad / coin** (không phải mốc level). OQ còn lại: spec từng tính năng mới (dt/gdd từng system), backend leaderboard web (không có networking hiện tại), nguồn lực build 4 tính năng này ở tier nào.
- Sau fix bug: giữ hash-loop (pool biến thể 20–303) làm content vô hạn hay đóng ở 303? — owner: user, sau playtest segment cuối; không chặn.
- **CHẶN `game-systems`:** Ad provider web nào (Poki/CrazyGames SDK)? — spike tích hợp 1–2 ngày; MVP #3 phụ thuộc.

## MVP Definition
**Core hypothesis**: "Puzzle conveyor-ball-sort giữ người chơi casual trên web qua 10 level đầu mà không cần meta mobile."

**Required for MVP**:
1. Build WebGL đạt ngưỡng đo được, load <10s, 60fps, 100 draw calls — **cách đo** (harness hiện chỉ rules/compile/test/smoke+capture): build size từ WebGL output; load<10s tính từ cold-request đầu tới input được ở build Poki/CrazyGames; fps + draw call lấy **max trong 60s Frame Debugger/Profiler chạy tay trên đúng 3 band Lv1 / Lv150 / Lv300**; mỗi con số ghi kèm lệnh đo.
2. Core loop đầy đủ cho **303 level thực tế** (tap-release-road-auto-capture, continue +4/+2, undo) **kèm story sửa bug Lv304**: hạ `MaxBundledLevels=314` về 303 hoặc thêm skip id thiếu trong `LevelLoader` (user chốt 2026-11-03).
3. Coin + life cơ bản trong UI web; rewarded ad **một** nguồn (provider chốt ở spike).
4. **Tắt toàn bộ module liveops cũ** (DailyBonus, MagicStreak, Journey, Chest, BattlePass, Leaderboard, WelcomeBack, Feedback, Monetization) bằng flag mặc định OFF trong `ModuleInstaller` — không xóa code vội. **Hướng liveops mới (user chốt 2026-11-03): Daily Tasks + Daily Reward (thay DailyBonus) + Leaderboard + Booster mở khoá bằng rewarded ad / coin** — thiết kế ở `game-systems`/`game-design`, chưa có trong code hiện tại.

**Explicitly NOT in MVP**:
- Reskin toàn bộ, liveops mới (Daily Tasks / Daily Reward / Leaderboard — cần backend, đưa vào tier sau), IAP tiền thật, hash-loop content mới, mechanics mới.
- Lưu ý quyết định booster: mở khoá booster bằng **xem quảng cáo + mua coin** (thay mốc level Lv4/8/15/18 hiện tại) — thuộc scope liveops mới, không vào MVP core.

### Sprint 0 — Đơn giản hóa luồng game (user chốt 2026-11-03)
1. **Ẩn tab, giữ code**: `PageIds` chỉ còn hoạt động `Home (Play)` + `Leaderboard`; Shop/Journey/Other ẩn khỏi UI (node disabled, không xóa scene).
2. **Module OFF**: `ModuleInstaller` flag-off WelcomeBack, MagicStreak, Journey, DailyBonus, Chest, BattlePass; **Leaderboard giữ** với dữ liệu mock/local làm placeholder (backend thật ở tier Alpha).
3. **Luồng phẳng**: Home → Play → in-game → win/lose → Home; không còn popup chặn (WelcomeBack/chest intro/journey nudge) sau bước 2.
4. **Booster giữ nguyên** mốc Lv4/8/15/18 + giá coin/ad hiện tại (`GameConfigAdapter.cs:43–81`) — đổi sang mở-khoá-by-ad/coin làm cùng liveops mới, sau spike SDK.
5. Không đụng: core loop, economy coin/life, 303 level.

### Scope Tiers
| Tier | Content | Features | Timeline |
|---|---|---|---|
| MVP | 303 level (file 1–303) | Core loop + ad continue + đo budget | ~3–4 tuần |
| Vertical Slice | 1 band level (vd Lv50–100) reskin hoàn chỉnh | Core loop + 1 liveops mới đầu tiên (Daily Tasks hoặc Daily Reward — chọn ở game-systems) theo Anchor | +3–4 tuần |
| Alpha | Toàn bộ 303 level reskin placeholder→final | Đủ bộ liveops mới: Daily Tasks + Daily Reward + Leaderboard (backend web) + booster mở khoá by ad/coin | +4 tuần |
| Full Vision | 303 level polished + liveops mới hoàn chỉnh (+ id 304–314 nếu quyết bù content) | Tất cả features, audio polish, portal-ready | 2–3 tháng, team 1–2 người |

## Next Steps
- [x] Configure the Unity project (`game-setup` — 2026-11-03)
- [ ] Spike ad-SDK web (Poki/CrazyGames) trả lời Open Question #3
- [ ] `game-design-review` trên concept doc này
- [ ] `game-systems`: phân rã concept + duyệt liveops (bỏ/thêm/giữ từng module) → `Docs/design/gdd/systems-index.md` → `game-gate systems-design`
- [ ] `game-design` per system → `game-design-review` per GDD → `game-gate technical-setup`
- [ ] `game-architecture` (đưa gameplay ra asmdef riêng) → `game-adr` → `game-manifest` → `game-architecture-review` → `game-gate pre-production`
- [ ] `game-epics` → `game-tasks` → `game-sprint-plan`
