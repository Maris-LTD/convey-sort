using Electron.Eject;
using Games.Core.Ui;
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
        private PopupManager _popupManager;

        private void Awake()
        {
            _popupManager = PopupManager.Instance;
        }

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
            return _popupManager.Show<T>();
        }

        public void Hide<T>() where T : PopupBase
        {
            _popupManager.Hide<T>();
        }

        public void Hide(PopupBase popup)
        {
            _popupManager.Hide(popup);
        }

        public bool IsShowing<T>() where T : PopupBase
        {
            return _popupManager.IsShowing<T>();
        }

        public T Get<T>() where T : PopupBase
        {
            return _popupManager.Get<T>();
        }
    }
}