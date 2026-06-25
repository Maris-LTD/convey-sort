# Keyed Usage — Multi instance lookup

Ví dụ keyed binding qua `EjectService<TKey, TObject>` (vd 1 service per name/id/enum).

## Setup

1. Tạo GameObject "BankMusic" — add `EjectScope` + `AudioBank` (key = "music", clip = nhạc nền)
2. Tạo GameObject "BankSfxClick" — add `EjectScope` + `AudioBank` (key = "click", clip = âm click)
3. Tạo GameObject "Player" — add `EjectScope` + `MusicPlayer` (literal key) hoặc `AudioPlayer` (dynamic key)
4. Play — clip phát theo key được register

## Pattern lookup

### Inject literal key (compile time)

```csharp
[Inject(key: "music")] private readonly AudioClip _bgm;
```
Weaver rewrite mỗi access → `EjectService<string, AudioClip>.Get("music")`.

### API runtime (dynamic key)

```csharp
var clip = Eject.GetService<string, AudioClip>(runtimeKey);
```
Dùng khi key chỉ biết runtime (vd từ string param, settings, etc.).

## Files

- `AudioBank.cs` — keyed register, mỗi instance 1 entry
- `AudioPlayer.cs` — dynamic key qua `Eject.GetService<...>(key)`
- `MusicPlayer.cs` (cùng file) — literal key qua `[Inject(key: ...)]`