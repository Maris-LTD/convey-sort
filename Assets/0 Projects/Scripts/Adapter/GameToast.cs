using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort
{
    public interface IGameToast
    {
        public void Show(string message, float duration = 2f);
    }
    
    public class GameToast : MonoBehaviour, IGameToast, IEjectable
    {
        private ToastManager _toastManager;
        
        private void Awake()
        {
            _toastManager = ToastManager.Instance;
        }

        public void Register(IScope scope)
        {
            scope.Register<IGameToast>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameToast>();    
        }


        public void Show(string message, float duration = 2)
        {
            _toastManager.Show(message, duration);
        }
    }
}