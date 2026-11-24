using Electron.Eject;
using UnityEngine;

namespace Electron.Eject.Samples.BasicUsage
{
    // Consumer — declare [Inject] readonly field.
    // Weaver xóa field tại compile, mọi access của _hello rewrite thành
    //   call EjectService<IHelloService>::get_Value()
    public class HelloConsumer : MonoBehaviour
    {
        [Inject] private readonly IHelloService _hello;

        private void Start()
        {
            // Service đã được HelloService.Register() set qua EjectScope.Awake() (-10000)
            // → tới Start() của consumer (default 0) thì _hello đã sẵn sàng.
            Debug.Log(_hello.Greet("World"));
        }
    }
}