using System.Collections.Generic;

// ReSharper disable All

namespace Electron.Infrastructure
{
    // IService nằm ở Eject (gói nền tảng) nên KHÔNG kế thừa ICompletable (ICompletable thuộc Core).
    // Tự khai báo IsCompleted() để service loading vẫn chờ được hoàn tất.
    public interface IService
    {
        string Name { get; }
        bool IsCompleted();
    }

    public class ServiceRegistry : List<IService>, IServiceRegistry { }

    public interface IServiceRegistry : IList<IService> { }
}
