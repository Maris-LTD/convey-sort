# Module Feedback

Âm thanh (sfx + nhạc + mixer), rung (MOST Haptic) và toast. Cài: import `Module.Feedback.unitypackage`, nội dung nằm ở `Assets/Modules/Feedback/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- plugin: DOTween (+ `DOTween.Modules`), TextMeshPro, Input System, `MOST_HapticFeedback` (thư mục `Assets/MOST_HapticFeedback`, có asmdef `MOST_HapticFeedback` ở `Scripts/`)

## Contract module cung cấp (Games.Core.Services)
| Contract | Lớp trong module | Đăng ký |
|---|---|---|
| `IGameAudio` | `AudioService` (MonoBehaviour, IEjectable; game có thể kế thừa để thêm nhạc riêng) | đặt trên GameObject có `EjectScope` |
| `IGameHaptic` | `GameHaptic` (MonoBehaviour, IEjectable) | đặt trên GameObject có `EjectScope` |
| `IGameToast` | `GameToast` (MonoBehaviour, IEjectable) | đặt trên GameObject có `EjectScope` ở scene có `ToastManager` |
| `IUiFeedback` | `UiFeedbackAdapter` | `EjectService<IUiFeedback>.Register(new UiFeedbackAdapter())` trong composition root |
| `IFeedbackSettings` | `FeedbackSettingsService` | `EjectService<IFeedbackSettings>.Register(new FeedbackSettingsService())` trong composition root |

## Dựng trong scene
- Scene khởi động (DontDestroyOnLoad): `AudioManager` + `SfxManager` + `MusicManager` + `AudioSettings` (gán `Audio/AudioMixer.mixer`, mixer có 2 tham số `MusicVolume`/`SfxVolume`), `HapticManager`.
- Scene có UI: `ToastManager` với `toastPrefab = Prefabs/ToastItem.prefab`.
- `SfxDatabase` là asset của game: mỗi dòng `id` (int) → `AudioClip`. Id là quy ước của game (BallSort dùng enum `SfxId`, drawer `[SfxId]` phía game hiện dropdown). Module chỉ tự biết 2 id: `FeedbackSfx.CoinCollect = 40` (giới hạn tần suất) và `FeedbackSfx.ButtonClick = 60` (âm click của `IUiFeedback`).

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/`; sửa thẳng tại chỗ. `Art/Common` là phần mang từ game sang.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
