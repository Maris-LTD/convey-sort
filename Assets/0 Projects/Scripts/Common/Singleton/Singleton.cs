using System;

namespace BallSort.Common.Singleton
{
    /// <summary>
    /// Generic Singleton dạng POCO (Plain Old C# Object).
    /// Thread-safe và sử dụng Lazy initialization.
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu lớp muốn tạo Singleton.</typeparam>
    public abstract class Singleton<T> where T : class
    {
        private static readonly Lazy<T> _instance = new Lazy<T>(() =>
        {
            // Sử dụng Reflection để khởi tạo class thừa kế, cho phép constructor 
            // của class thừa kế có thể là private hoặc protected để ngăn việc gọi new.
            var instance = Activator.CreateInstance(typeof(T), true) as T;
            return instance;
        });

        public static T Instance => _instance.Value;
    }
}
