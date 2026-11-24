using System;

namespace Electron.Eject
{
    // Đánh dấu field cần resolve qua EjectService<T> bởi IL Weaver.
    // Sau weaving, field BỊ XÓA và mọi access trong code → call EjectService<T>::get_Value()
    // (default) hoặc EjectService<TKey, T>::Get(key) (keyed).
    //
    // Ràng buộc field:
    //   - PHẢI là  readonly  (compile-time enforce no-write outside ctor)
    //   - KHÔNG có initializer (= ...)
    //   - KHÔNG được static (trừ khi declaring type là static class)
    //   - KHÔNG combine [SerializeField]
    //
    // Vi phạm sẽ bị weaver reject với mã EJECTxxx.
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class InjectAttribute : Attribute
    {
        // Optional key cho keyed binding (string, enum, struct, ...).
        // null → default binding qua EjectService<T>.
        // non-null → keyed binding qua EjectService<TKey, TObject>.
        public object Key { get; }

        public InjectAttribute(object key = null)
        {
            Key = key;
        }
    }
}
