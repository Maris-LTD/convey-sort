using UnityEngine;
using UnityEngine.Events;

namespace BallSort.Utils
{
    public class BuildVariantEvent : MonoBehaviour
    {
        [SerializeField] private BuildVariantMask runIn = BuildVariantMask.QA | BuildVariantMask.Marketing;
        [SerializeField] private UnityEvent onAwake;

        private void Awake()
        {
            if (runIn.MatchesCurrentVariant())
            {
                onAwake?.Invoke();
            }
        }
    }
}
