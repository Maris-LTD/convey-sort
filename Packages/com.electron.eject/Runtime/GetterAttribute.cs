using System;

namespace Electron.Eject
{
    // Đánh dấu PARTIAL METHOD để Roslyn Source Generator emit implementation từ signature.
    //
    // 4 patterns hỗ trợ:
    //   1. T Get()                     → return EjectService<T>.Value
    //   2. T Get(TKey key)             → return EjectService<TKey, T>.Get(key)
    //   3. bool TryGet(out T value)    → value = EjectService<T>.Value; return value != null
    //   4. bool TryGet(TKey, out T)    → value = EjectService<TKey,T>.Get(key); return value != null
    //
    // Yêu cầu:
    //   - Method PHẢI khai báo `partial` (không có body)
    //   - Class chứa method PHẢI khai báo `partial`
    //
    // Example:
    //   public partial class FooFactory {
    //       [Getter] public partial IFoo GetFoo();
    //       [Getter] public partial IBar GetBar(string key);
    //       [Getter] public partial bool TryGetFoo(out IFoo foo);
    //       [Getter] public partial bool TryGetBar(string key, out IBar bar);
    //   }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class GetterAttribute : Attribute
    {
    }
}