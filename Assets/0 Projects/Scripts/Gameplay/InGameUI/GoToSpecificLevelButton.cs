using BallSort.GameFlow;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Games.Modules.GameFlow;

namespace BallSort.Gameplay
{
    public class GoToSpecificLevelButton : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private Button goButton;

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly ILevelFlowService _levelFlowService;
        [Inject] private readonly IUserDataDebug _userDataDebug;
        
        private LoadingPopup _loadingPopup;
        
        private void Awake()
        {
            goButton.onClick.AddListener(HandleGoToSpecificLevel);
        }

        private void HandleGoToSpecificLevel()
        {
            var level = int.Parse(inputField.text);
            _userDataDebug?.SetLevel(level);
            _loadingPopup = _gamePopup.Get<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(() =>
                {
                    // Phải qua GotoInGame chứ không ToggleInGame: nhảy thẳng vào board thì SDK không
                    // fetch level đích, LevelLoader chỉ còn đọc cache và rơi về bản bundled trong
                    // project — tức QA soi một bộ level khác hẳn bộ đang live trên console.
                    // Tween chạy trong onEntered vì cổng chờ mạng tới 3s: tắt loading theo nhịp 0.5s
                    // cũ sẽ để màn hình trống từ lúc loading tắt tới lúc board dựng.
                    bool entered = _levelFlowService.GotoInGame(level,
                        () => _loadingPopup.TweenProgress(1, 0.5f, () => _gamePopup.Hide<LoadingPopup>()));

                    // Bị chặn (một cú vào màn khác đang trong cổng) = không ai bắn onEntered nữa.
                    // StartManualLoading đã tắt auto-hide, nên không tự dọn ở đây là overlay kẹt cứng
                    // tới hết phiên. Cửa sổ này rộng đúng 3s khi blob còn nguội — lúc QA hay bấm dồn.
                    if (!entered) _gamePopup.Hide<LoadingPopup>();
                });
            }

            _gamePopup.Show<LoadingPopup>();
            _loadingPopup.StartManualLoading();
        }
    }
}