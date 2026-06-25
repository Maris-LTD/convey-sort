using Electron.Eject;
using UnityEngine;

namespace Electron.Eject.Samples.BasicUsage
{
    // Service contract.
    public interface IHelloService
    {
        string Greet(string name);
    }

    // Service provider — MonoBehaviour implement IEjectable.
    // Weaver auto thêm [RequireComponent(typeof(EjectScope))] khi compile.
    public class HelloService : MonoBehaviour, IHelloService, IEjectable
    {
        public string Greet(string name) => $"Hello, {name}!";

        public void Register(IScope scope) => scope.Register<IHelloService>(this);
        public void Unregister(IScope scope) => scope.Unregister<IHelloService>();
    }
}
