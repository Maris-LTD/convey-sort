using Games.Core.Ui;

namespace Games.Core.Services
{
    public interface IGamePopup
    {
        public T Show<T>() where T : PopupBase;
        public void Hide<T>() where T : PopupBase;
        public void Hide(PopupBase popup);
        public bool IsShowing<T>() where T : PopupBase;
        public bool IsVisible<T>() where T : PopupBase;
        public bool IsAnyVisible();
        public T Get<T>() where T : PopupBase;
    }
}
