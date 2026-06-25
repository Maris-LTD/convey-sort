using Electron.Infrastructure;
using UnityEngine;

namespace Electron.Eject
{
    [DefaultExecutionOrder(EXECUTION_ORDER)]
    public sealed class EjectScope : MonoBehaviour, IScope
    {
        public const int EXECUTION_ORDER = -10000;

        private void Awake()
        {
            var registry = EjectService<IServiceRegistry>.Value;
            var ejects = gameObject.GetComponents<IEjectable>();
            foreach (var target in ejects)
                target.Register(registry);
            foreach (var target in ejects)
                target.Register(this);
            var dispose = gameObject.AddComponent<EjectDispose>();
            dispose.ejects = ejects;
            dispose.scope = this;
            dispose.registry = registry;
        }

        public void Register<TObject>(TObject obj) => EjectService<TObject>.Register(obj);
        public void Unregister<TObject>() => EjectService<TObject>.Unregister();
        public void Register<TKey, TObject>(TKey key, TObject obj) => EjectService<TKey, TObject>.Register(key, obj);
        public void Unregister<TKey, TObject>(TKey key) => EjectService<TKey, TObject>.Unregister(key);
    }

    [DefaultExecutionOrder(EXECUTION_ORDER)]
    public sealed class EjectDispose : MonoBehaviour
    {
        public const int EXECUTION_ORDER = 10000;

        public IEjectable[] ejects;
        public EjectScope scope;
        public IServiceRegistry registry;

        private void OnDestroy()
        {
            foreach (var target in ejects)
                target.Unregister(scope);
            foreach (var target in ejects)
                target.Unregister(registry);
        }
    }

    public interface IScope
    {
        void Register<TObject>(TObject obj);
        void Unregister<TObject>();
        void Register<TKey, TObject>(TKey key, TObject obj);
        void Unregister<TKey, TObject>(TKey key);
    }

    public interface IEjectable
    {
        void Register(IScope scope) { }

        void Unregister(IScope scope) { }
        
        void Register(IServiceRegistry registry) { }
        void Unregister(IServiceRegistry registry) { }
    }
}
