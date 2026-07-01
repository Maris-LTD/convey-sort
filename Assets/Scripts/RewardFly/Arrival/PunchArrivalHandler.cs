using DG.Tweening;
using UnityEngine;

namespace MNV.RewardFly
{
    public class PunchArrivalHandler : MonoBehaviour, IRewardArrivalHandler
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float punchScale = 0.13f;
        [SerializeField] private float punchDuration = 0.11f;
        [SerializeField] private int vibrato = 5;
        [SerializeField] private float elasticity = 0.5f;

        private Tween _tween;

        private RectTransform Target => target != null ? target : (RectTransform)transform;

        public void OnRewardArrived(string rewardId)
        {
            Debug.Log(rewardId);
            
            if (_tween != null && _tween.IsActive() && _tween.IsPlaying())
                return;

            Target.localScale = Vector3.one;
            _tween = Target.DOPunchScale(Vector3.one * punchScale, punchDuration, vibrato, elasticity);
        }

        public void OnAllArrived(string rewardId) { }
    }
}
