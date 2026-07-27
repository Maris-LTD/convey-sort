using Electron.Eject;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class MagicStreakEndLevel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private void OnEnable()
        {
            if (_magicStreakController.IsEventCompleted)
            {
                gameObject.SetActive(false);
                return;
            }

            if (!_magicStreakController.IsEventActive)
            {
                _canvasGroup.alpha = 0f;
                return;
            }

            _canvasGroup.alpha = 1f;
        }
    }
}