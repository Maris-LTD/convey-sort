using Electron.Eject;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class ProfileEditorAdapter : IProfileEditor
    {
        [Inject] private readonly IGamePopup _gamePopup;

        public void Open()
        {
            if (_gamePopup.IsShowing<EditInfoPopup>())
                return;

            _gamePopup.Show<EditInfoPopup>();
        }
    }
}
