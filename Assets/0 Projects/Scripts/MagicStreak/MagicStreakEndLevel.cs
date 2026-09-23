using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class MagicStreakEndLevel : MonoBehaviour, ILevelResultContent
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        [Inject] private readonly IMagicStreakController _magicStreakController;
        [Inject] private readonly IGameUserData _userData;

        // Level VỪA CHƠI mà end-level popup này đại diện. -1 = chưa được set (vd màn thua
        // không gọi Setup) -> fallback _userData.Level. Thua không ++ level nên fallback vẫn
        // đúng; thắng thì _userData.Level đã bị ++ TRƯỚC khi win popup hiện nên phải nhận
        // level thật qua Setup, tránh rò slider sang màn win của level ngay dưới mốc trigger.
        private int _completedLevel = -1;

        private void OnEnable() => Apply();

        /// <summary>Win popup gọi với level vừa chơi (số hiển thị "Level X").</summary>
        public void Setup(int completedLevel)
        {
            _completedLevel = completedLevel;
            Apply();
        }

        private void Apply()
        {
            if (_magicStreakController == null)
                return;

            if (_magicStreakController.IsEventCompleted)
            {
                gameObject.SetActive(false);
                return;
            }

            // Tuần trước bị tắt do completed -> mở lại cho event tuần mới.
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            int levelForGate = _completedLevel >= 0 ? _completedLevel : _userData.Level;

            bool show = _magicStreakController.IsEventActive
                        && levelForGate >= _magicStreakController.TriggerLevel;

            // alpha 0 vẫn ăn raycast -> slider vô hình mở được popup của event không chạy.
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = show ? 1f : 0f;
                _canvasGroup.blocksRaycasts = show;
                _canvasGroup.interactable = show;
            }
        }
    }
}