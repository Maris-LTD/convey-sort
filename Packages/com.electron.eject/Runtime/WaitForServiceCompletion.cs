using Electron.Eject;
using UnityEngine;

namespace Electron.Infrastructure
{
    // Chờ tới khi MỌI IService trong registry báo IsCompleted(). Nằm cùng tầng Eject với
    // IService/IServiceRegistry để không kéo phụ thuộc ngược.
    public class WaitForServiceCompletion : CustomYieldInstruction
    {
        [Inject] private readonly IServiceRegistry serviceRegistry;

        public override bool keepWaiting
        {
            get
            {
                foreach (var service in EjectService<IServiceRegistry>.Value)
                    if (!service.IsCompleted())
                        return true;

                return false;
            }
        }
    }
}
