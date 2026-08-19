using UnityEngine;

namespace BallSort.Gameplay
{

    public class ChainedLinkView : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string breakTrigger = "Break";
        [SerializeField] private float breakDuration = 0.35f;

        [Tooltip("Kéo dãn trục Z cục bộ cho vừa khoảng cách hai hàng. Tắt khi art là khung cứng cỡ cố định.")]
        [SerializeField] private bool stretchLength = true;

        [SerializeField] private float lengthPadding = 0.2f;

        private float _breakTimer = -1f;

        public bool IsBroken => _breakTimer >= 0f;

        public void ResetState()
        {
            _breakTimer = -1f;
            gameObject.SetActive(true);
        }

        // offset là một hằng dùng chung cho MỌI lò xo của cụm, nên tất cả nằm cùng một cao độ/độ sâu —
        // không cộng dồn theo chỉ số mắt xích.
        public void Place(Vector3 a, Vector3 b, Vector3 offset)
        {
            transform.position = (a + b) * 0.5f + offset;

            Vector3 dir = a - b;
            dir.z = 0f;
            float distance = dir.magnitude;
            if (distance <= 0.0001f) return;

            // Trục chiều dài là Z cục bộ (giống LongMoverView): xoay theo hướng nối hai hàng rồi kéo Z.
            transform.rotation = Quaternion.LookRotation(dir / distance, Vector3.forward);

            if (!stretchLength) return;

            var scale = transform.localScale;
            scale.z = distance + lengthPadding;
            transform.localScale = scale;
        }

        public void PlayBreak()
        {
            if (IsBroken) return;

            if (animator != null && animator.runtimeAnimatorController != null &&
                !string.IsNullOrEmpty(breakTrigger))
            {
                animator.SetTrigger(breakTrigger);
                _breakTimer = Mathf.Max(0.01f, breakDuration);
                return;
            }

            _breakTimer = 0f;
            gameObject.SetActive(false);
        }

        public void BreakInstant()
        {
            _breakTimer = 0f;
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_breakTimer <= 0f) return;

            _breakTimer -= Time.deltaTime;
            if (_breakTimer > 0f) return;

            _breakTimer = 0f;
            gameObject.SetActive(false);
        }
    }
}
