#if EJECT_MULTI_THREAD
using System.Collections.Concurrent;
#else
using System.Collections.Generic;
#endif

namespace Electron.Eject
{
    // Default binding: 1 service per type T.
    // IL Weaver rewrite mỗi access [Inject] field thành: call EjectService<T>::get_Value()
    //
    // Thread safety: reference type read là atomic CLR guarantee. Service register/swap
    // chỉ nên xảy ra trên main thread (default Eject là single-thread).
    public static class EjectService<T>
    {
        public static T Value { get; private set; }

        public static void Register(T value) => Value = value;

        public static void Unregister() => Value = default;
    }

    // Keyed binding: nhiều TObject lookup theo TKey concrete (string, enum, struct).
    //
    // Thread safety:
    //   - Default (no define): Dictionary<TKey, TObject> — fast (~25 ns lookup),
    //     KHÔNG thread-safe. Caller phải đảm bảo single-thread.
    //   - Define EJECT_MULTI_THREAD: ConcurrentDictionary<TKey, TObject> — slow hơn
    //     (~80-100 ns lookup), thread-safe cho concurrent read/write.
    //
    // Switch qua Player Settings → Scripting Define Symbols: thêm "EJECT_MULTI_THREAD".
    public static class EjectService<TKey, TObject>
    {
#if EJECT_MULTI_THREAD
        private static readonly ConcurrentDictionary<TKey, TObject> _instances = new();

        public static TObject Get(TKey key) =>
            _instances.TryGetValue(key, out var v) ? v : default;

        public static void Register(TKey key, TObject value) => _instances[key] = value;

        public static void Unregister(TKey key) => _instances.TryRemove(key, out _);
#else
        private static readonly Dictionary<TKey, TObject> _instances = new();

        public static TObject Get(TKey key) =>
            _instances.TryGetValue(key, out var v) ? v : default;

        public static void Register(TKey key, TObject value) => _instances[key] = value;

        public static void Unregister(TKey key) => _instances.Remove(key);
#endif
    }

    // Public API thay thế reflection field access.
    // Dùng cho: unit test mock, runtime introspection, code không qua [Inject] field.
    public static class Eject
    {
        public static T GetService<T>() => EjectService<T>.Value;

        public static TObject GetService<TKey, TObject>(TKey key) => EjectService<TKey, TObject>.Get(key);
    }
}
