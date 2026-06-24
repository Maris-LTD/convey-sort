# Basic Usage — Hello World

Minimal example: 1 service provider + 1 consumer trên cùng 1 GameObject.

## Setup trong Unity

1. Tạo empty GameObject "Hello"
2. Add component: `EjectScope` (auto-added khi add HelloService nhờ `[RequireComponent]`)
3. Add component: `HelloService`
4. Add component: `HelloConsumer`
5. Play — Console log `Hello, World!`

## Lifecycle

- `EjectScope.Awake()` (order -10000) → scan `IEjectable` cùng GameObject → call `Register(this)`
- `HelloService.Register(scope)` → `scope.Register<IHelloService>(this)` → `EjectService<IHelloService>.Value = this`
- `HelloConsumer.Start()` (order 0) → access `_hello` → weaver-rewritten `EjectService<IHelloService>.Value` → trả service instance
- Khi GameObject destroy: `EjectDispose.OnDestroy()` (order +10000) → call `Unregister(scope)` → cleanup

## Files

- `HelloService.cs` — service provider
- `HelloConsumer.cs` — consumer với `[Inject] readonly` field
