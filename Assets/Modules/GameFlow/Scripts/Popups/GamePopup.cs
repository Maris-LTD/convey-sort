using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.GameFlow
{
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

        public bool IsVisible<T>() where T : PopupBase
        {
            return _popupManager.IsVisible<T>();
        }

        public bool IsAnyVisible()
        {
            return _popupManager.IsAnyVisible();
        }

        public T Get<T>() where T : PopupBase
        {
            return _popupManager.Get<T>();
        }
    }
}