using System;
using System.Collections;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class AnimatorChestAnimation : ChestAnimationBase
    {
        [SerializeField] private Animator animator;

        [Header("State names")]
        [SerializeField] private string closedStateName = "Chest_Tier{0}_Idle";
        [SerializeField] private string openStateName = "Chest_Tier{0}_Open";

        [Header("Open method (tùy chọn)")]
        [SerializeField] private string openTrigger = "";
        [SerializeField] private string tierParam = "";

        [Header("Timing")]
        [SerializeField] private float openDuration = 0.35f;

        [Header("Tier")]
        [SerializeField] private int maxTier = 3;

        private Coroutine waitRoutine;
        private Action onCompleteCallback;
        private int tier = 1;

        public override float Duration => openDuration;
        public override bool IsPlaying => waitRoutine != null;
        
        private string ClosedState => ResolveState(closedStateName);
        private string OpenState => ResolveState(openStateName);

        private string ResolveState(string name) =>
            !string.IsNullOrEmpty(name) && name.Contains("{0}")
                ? string.Format(name, tier)
                : name;

        private void Reset()
        {
            animator = GetComponent<Animator>();
        }

        public override void SetTier(int tier)
        {
            this.tier = Mathf.Clamp(tier, 1, Mathf.Max(1, maxTier));
            if (animator != null && !string.IsNullOrEmpty(tierParam))
                animator.SetInteger(tierParam, this.tier);
        }

        public override void ResetToClosed()
        {
            StopWait();
            onCompleteCallback = null;

            if (animator == null)
                return;

            if (!string.IsNullOrEmpty(openTrigger))
                animator.ResetTrigger(openTrigger);
            
            PlayState(ClosedState, 0f);
        }

        public override void Play(Action onComplete = null)
        {
            StopWait();
            onCompleteCallback = onComplete;

            if (animator == null)
            {
                FireComplete();
                return;
            }

            if (!string.IsNullOrEmpty(openTrigger))
                animator.SetTrigger(openTrigger);
            else
                PlayState(OpenState, 0f);
            
            if (isActiveAndEnabled)
                waitRoutine = StartCoroutine(WaitOpen());
            else
                FireComplete();
        }

        public override void ShowOpened()
        {
            StopWait();

            if (animator != null)
            {
                if (!string.IsNullOrEmpty(openTrigger))
                    animator.ResetTrigger(openTrigger);

                PlayState(OpenState, 1f);
            }
            
            FireComplete();
        }
        
        private void PlayState(string stateName, float normalizedTime)
        {
            if (animator == null || string.IsNullOrEmpty(stateName))
                return;

            if (!animator.HasState(0, Animator.StringToHash(stateName)))
            {
                Debug.LogError(
                    $"[AnimatorChestAnimation] Animator Controller thiếu state \"{stateName}\" (tier={tier}). " +
                    "Kiểm tra closedStateName/openStateName có khớp tên state trong controller không " +
                    "(vd controller đặt \"Chest_Tier_1_Idle\" thì field phải là \"Chest_Tier_{0}_Idle\").",
                    this);
                return;
            }

            animator.Play(stateName, 0, normalizedTime);
            animator.Update(0f);
        }

        private IEnumerator WaitOpen()
        {
            yield return new WaitForSeconds(openDuration);
            waitRoutine = null;
            FireComplete();
        }

        private void FireComplete()
        {
            Action cb = onCompleteCallback;
            onCompleteCallback = null;
            cb?.Invoke();
        }

        private void StopWait()
        {
            if (waitRoutine != null)
            {
                StopCoroutine(waitRoutine);
                waitRoutine = null;
            }
        }

        private void OnDisable()
        {
            StopWait();
            onCompleteCallback = null;
        }
    }
}
