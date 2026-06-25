# Electron Eject

Fast, lightweight dependency injection for Unity with **zero runtime overhead** via IL Weaving.

## Overview

**Electron Eject** is a compile-time DI container that uses IL Weaving (Mono.Cecil) to rewrite `[Inject]` field access directly into service lookups. No reflection, no codegen factories — just the service reference you wrote.

```csharp
public class MyConsumer : MonoBehaviour
{
    [Inject] readonly IMyService _service;  // Woven to: EjectService<IMyService>.Value
    
    void Start() => Debug.Log(_service.DoSomething());
}
```

## Features

- **Field-level injection** via `[Inject]` attribute
- **Default binding**: 1 service per type
- **Keyed binding**: multiple instances per type via string/enum/struct keys
- **Scoped registration** with `IEjectable` interface (auto-lifetime management)
- **Zero allocation** at lookup time (static generic + dictionary for keyed)
- **Thread-safe option**: enable `EJECT_MULTI_THREAD` define for concurrent access
- **Compile-time validation**: weaver rejects invalid `[Inject]` fields with clear error codes

## Installation

1. Copy this package into `Packages/` folder of your Unity project, or
2. Add via git URL in Package Manager:
   ```
   https://github.com/YOUR_ORG/com.electron.eject.git
   ```

**Requirements:**
- Unity 6000.3+
- Mono.Cecil 1.11.4 (auto-included)

## Quick Start

### Basic Usage (Default Binding)

**1. Define service contract:**
```csharp
public interface IGreeter
{
    string Greet(string name);
}
```

**2. Implement and register:**
```csharp
public class Greeter : MonoBehaviour, IGreeter, IEjectable
{
    public string Greet(string name) => $"Hello, {name}!";

    public void Register(IScope scope) => scope.Register<IGreeter>(this);
    public void Unregister(IScope scope) => scope.Unregister<IGreeter>();
}
```

**3. Inject into consumers:**
```csharp
public class GreetingUI : MonoBehaviour
{
    [Inject] readonly IGreeter _greeter;

    void Start() => Debug.Log(_greeter.Greet("World"));
}
```

**4. Set up in scene:**
- Add both `Greeter` and `GreetingUI` to a GameObject
- Add `EjectScope` component (or add via `[RequireComponent]`)
- Play — runs!

**Lifecycle:**
- `EjectScope.Awake()` → scans `IEjectable` instances → calls `Register(scope)`
- Consumer `Start()` / `Update()` → accesses `[Inject]` field → weaver rewrites to `EjectService<IGreeter>.Value`
- `OnDestroy()` → calls `Unregister()` → cleanup

### Keyed Binding (Multiple Instances)

Register multiple instances of the same type with keys:

```csharp
public class AudioManager : MonoBehaviour, IEjectable
{
    public void Register(IScope scope)
    {
        scope.Register<string, IPlayer>("bgm", new AudioPlayer("bgm"));
        scope.Register<string, IPlayer>("sfx", new AudioPlayer("sfx"));
    }

    public void Unregister(IScope scope)
    {
        scope.Unregister<string, IPlayer>("bgm");
        scope.Unregister<string, IPlayer>("sfx");
    }
}

public class SoundUI : MonoBehaviour
{
    [Inject("bgm")] readonly IPlayer _bgmPlayer;
    [Inject("sfx")] readonly IPlayer _sfxPlayer;

    void Start()
    {
        _bgmPlayer.Play();  // Woven to: EjectService<string, IPlayer>.Get("bgm")
        _sfxPlayer.Play();  // Woven to: EjectService<string, IPlayer>.Get("sfx")
    }
}
```

## API Reference

### Attributes

#### `[Inject(key = null)]`

Marks a field for dependency injection. Weaver will rewrite the field access.

**Constraints:**
- Field MUST be `readonly`
- Field MUST NOT have an initializer
- Field MUST NOT be `static` (except in static classes)
- Field MUST NOT be combined with `[SerializeField]`

**Parameters:**
- `key` (optional): binding key for keyed lookups (string, enum, struct, etc.). `null` = default binding.

**Error codes:**
- `EJECT001`: Field not `readonly`
- `EJECT002`: Field has initializer
- `EJECT003`: Field is static
- `EJECT004`: Field uses `[SerializeField]`

### Service Registration

#### `EjectService<T>`

Default binding container for type `T`.

```csharp
public static class EjectService<T>
{
    public static T Value { get; private set; }
    public static void Register(T value) => Value = value;
    public static void Unregister() => Value = default;
}
```

#### `EjectService<TKey, TObject>`

Keyed binding container. Uses `Dictionary<TKey, TObject>` by default, or `ConcurrentDictionary<TKey, TObject>` if `EJECT_MULTI_THREAD` is defined.

```csharp
public static class EjectService<TKey, TObject>
{
    public static TObject Get(TKey key) => ...;
    public static void Register(TKey key, TObject value) => ...;
    public static void Unregister(TKey key) => ...;
}
```

### Public API

#### `Eject.GetService<T>()`

Get default-bound service (for reflection-based access, testing, or runtime lookup).

```csharp
var greeter = Eject.GetService<IGreeter>();
```

#### `Eject.GetService<TKey, TObject>(TKey key)`

Get keyed service.

```csharp
var bgmPlayer = Eject.GetService<string, IPlayer>("bgm");
```

### Interfaces

#### `IEjectable`

Implement on any MonoBehaviour that provides services. Weaver auto-scans at `EjectScope.Awake()`.

```csharp
public interface IEjectable
{
    void Register(IScope scope);
    void Unregister(IScope scope);
}

public interface IScope
{
    void Register<T>(T value);
    void Unregister<T>();
    void Register<TKey, TObject>(TKey key, TObject value);
    void Unregister<TKey, TObject>(TKey key);
}
```

#### `IService`

Optional interface for service lifecycle tracking (used by `ServiceRegistry`).

```csharp
public interface IService
{
    string Name { get; }
    bool IsCompleted();
}
```

## Advanced Topics

### Thread Safety

By default, Eject is **single-threaded**. For concurrent access, enable in Player Settings → Scripting Define Symbols:

```
EJECT_MULTI_THREAD
```

This switches `Dictionary<TKey, TObject>` → `ConcurrentDictionary<TKey, TObject>`. Lookup cost increases ~3–4× (from ~25 ns to ~80–100 ns).

### Manual Service Lookup

Use the public `Eject` API for cases where field injection isn't possible (unit tests, runtime discovery, non-MonoBehaviour code):

```csharp
// Default binding
public var service = Eject.GetService<IMyService>();

// Keyed binding
var player = Eject.GetService<string, IPlayer>("bgm");
```

### IL Weaving Details

The IL Weaver (Unity IL Post-Processor) rewrites code at compile time:

**Input:**
```csharp
public class Consumer : MonoBehaviour
{
    [Inject] readonly IService _service;
    void Start() => _service.Do();
}
```

**After weaving:**
```csharp
public class Consumer : MonoBehaviour
{
    void Start() => EjectService<IService>.Value.Do();
}
```

The field is **completely removed** (no storage overhead).

### Service Lifecycle Management

Pair `IEjectable` with `EjectScope` for automatic registration/cleanup:

1. **Registration** (`Awake`, order -10000):
   - `EjectScope` finds all `IEjectable` on the same GameObject
   - Calls `Register(scope)` on each
   - Services now accessible to consumers

2. **Consumer access** (`Start` onward):
   - Weaver-rewritten `[Inject]` fields resolve via `EjectService<T>.Value`
   - Direct lookups via `Eject.GetService<T>()`

3. **Cleanup** (`OnDestroy`, order +10000):
   - Calls `Unregister()` on all registered services
   - Clears `EjectService<T>.Value`

## Examples

See the `Samples~/` folder:

- **BasicUsage**: Hello world with default binding
- **KeyedUsage**: Multi-instance lookup with string keys (audio player example)

Run samples:
1. In Package Manager, expand Electron Eject → Samples
2. Click "Import" on desired sample
3. Open scene in `Samples~/SampleName/`
4. Play

## Troubleshooting

### `EJECT001: Field must be readonly`

```csharp
// ❌ Wrong
[Inject] IService _service;

// ✓ Correct
[Inject] readonly IService _service;
```

### `EJECT002: Field cannot have initializer`

```csharp
// ❌ Wrong
[Inject] readonly IService _service = null;

// ✓ Correct
[Inject] readonly IService _service;
```

### Field is `null` at runtime

- Ensure `EjectScope` is on the same GameObject as the consumer
- Ensure service was registered before consumer `Start()` runs
- Check that service implements `IEjectable` and properly calls `scope.Register<T>(this)`

### "Service not found" in keyed lookup

- Verify key value matches exactly (case-sensitive for strings)
- Check service is registered before lookup:
  ```csharp
  var player = Eject.GetService<string, IPlayer>("bgm");  // May be null if not registered
  if (player != null) player.Play();
  ```

## Performance

Typical lookup performance (microbenchmark on .NET 6):

| Scenario | Time | Allocations |
|----------|------|-------------|
| Default binding (`EjectService<T>.Value`) | ~5 ns | 0 |
| Keyed lookup (Dictionary) | ~25 ns | 0 |
| Keyed lookup (ConcurrentDictionary) | ~80–100 ns | 0 |
| Reflection-based DI | ~5–10 μs | variable |

Field access is **zero-cost** — weaver eliminates the field entirely.

## License

MIT License. See LICENSE file for details.

## Contributing

Bug reports and feature requests welcome! Submit via GitHub Issues.
