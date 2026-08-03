using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class TunnelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private Transform pivot0Release;
        [SerializeField] private Transform pivot1Release;
        [SerializeField] private Transform startPivot;
        [SerializeField] private System.Collections.Generic.List<Transform> slots;

        public System.Collections.Generic.List<Transform> Slots => slots;
        public Transform Pivot0Release => pivot0Release;
        public Transform Pivot1Release => pivot1Release;
        public Transform StartPivot => startPivot;

        public void SetRemainingCount(int count)
        {
            if (remainingText != null)
            {
                remainingText.text = count.ToString();
            }

            remainingText.gameObject.SetActive(count > 0);
        }
    }
}