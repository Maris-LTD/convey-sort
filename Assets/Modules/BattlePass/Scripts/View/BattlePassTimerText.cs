using Electron.Eject;
using TMPro;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class BattlePassTimerText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;

        [Inject] private readonly BattlePassService _service;

        private void Reset()
        {
            timerText = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            if (timerText == null)
                timerText = GetComponent<TextMeshProUGUI>();
            InvokeRepeating(nameof(Tick), 0f, 1f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(Tick));
        }

        private void Tick()
        {
            bool running = _service != null && (_service.IsActive || _service.State == BattlePassState.Eligible);
            timerText.text = running ? BattlePassFormat.Remaining(_service.Remaining) : BattlePassFormat.CompletedText;
        }
    }
}
