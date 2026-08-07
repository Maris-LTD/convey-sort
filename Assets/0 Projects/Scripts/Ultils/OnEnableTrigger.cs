using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace BallSort.Utils
{
    public class OnEnableTrigger : MonoBehaviour
    {
        [SerializeField] private float delay;
        [SerializeField] private bool unscaledTime;
        [SerializeField] private bool triggerOnce;
        [SerializeField] private UnityEvent onTrigger;

        private bool _triggered;

        private void OnEnable()
        {
            if (triggerOnce && _triggered) return;

            if (delay <= 0f)
            {
                Trigger();
                return;
            }

            StartCoroutine(TriggerDelayed());
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        private IEnumerator TriggerDelayed()
        {
            if (unscaledTime)
                yield return new WaitForSecondsRealtime(delay);
            else
                yield return new WaitForSeconds(delay);

            Trigger();
        }

        private void Trigger()
        {
            _triggered = true;
            onTrigger?.Invoke();
        }
    }
}
