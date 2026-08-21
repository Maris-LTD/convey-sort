using BallSort.Tutorial;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class TutorialEnabledToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;

        private void Start()
        {
            toggle.SetIsOnWithoutNotify(TutorialManager.IsTutorialEnabled);
            toggle.onValueChanged.AddListener(HandleToggleChanged);
        }

        private void OnDestroy()
        {
            toggle.onValueChanged.RemoveListener(HandleToggleChanged);
        }

        private void HandleToggleChanged(bool isOn)
        {
            TutorialManager.IsTutorialEnabled = isOn;
        }
    }
}
