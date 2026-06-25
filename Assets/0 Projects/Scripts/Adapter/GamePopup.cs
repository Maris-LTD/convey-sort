using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort
{
    public interface IGamePopup
    {

        public T Show<T>() where T : PopupBase;
        public void Hide<T>() where T : PopupBase;
        public void Hide(PopupBase popup);
        public bool IsShowing<T>() where T : PopupBase;
        public T Get<T>() where T : PopupBase;
    }
    
    public class GamePopup : MonoBehaviour, IGamePopup, IEjectable
    {
        public void Register(IScope scope)
        {
            scope.Register<IGamePopup>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGamePopup>();
        }

        public T Show<T>() where T : PopupBase
        {
            return PopupManager.Instance.Show<T>();
        }

        public void Hide<T>() where T : PopupBase
        {
            PopupManager.Instance.Hide<T>();
        }

        public void Hide(PopupBase popup)
        {
            PopupManager.Instance.Hide(popup);
        }

        public bool IsShowing<T>() where T : PopupBase
        {
            return PopupManager.Instance.IsShowing<T>();
        }

        public T Get<T>() where T : PopupBase
        {
            return PopupManager.Instance.Get<T>();
        }
    }
}