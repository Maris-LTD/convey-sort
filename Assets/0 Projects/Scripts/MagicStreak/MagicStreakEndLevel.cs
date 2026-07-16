using System.Collections;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    public class MagicStreakEndLevel : MonoBehaviour
    {
        [SerializeField] private Image[] _streakItems;
        [SerializeField] private Transform[] _crownItems;
        [SerializeField] private CanvasGroup _canvasGroup;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private const float ActiveScale = 1.1f;
        private const float StepDelay = 0.15f;

        private int _currentStreak;

        private void Awake()
        {
            _currentStreak = _magicStreakController.CurrentStreak;
            for (var i = 0; i < _streakItems.Length; i++)
                ApplyState(i, i < _currentStreak, i == _currentStreak - 1, animate: false);
        }

        private void OnEnable()
        {
            StartCoroutine(Refresh());
        }

        private IEnumerator Refresh()
        {
            if (_magicStreakController.IsEventCompleted)
            {
                gameObject.SetActive(false);
                yield break;
            }

            yield return null;

            if (!_magicStreakController.IsEventActive)
            {
                _canvasGroup.alpha = 0f;
                yield break;
            }

            _canvasGroup.alpha = 1f;


            var newStreak = _magicStreakController.CurrentStreak;
            if (_currentStreak == newStreak) yield break;

            StartCoroutine(newStreak > _currentStreak
                ? DoIncreaseAnimation(newStreak)
                : DoDecreaseAnimation(newStreak));
        }

        private IEnumerator DoIncreaseAnimation(int newStreak)
        {
            DemoteActiveItem();

            for (var i = _currentStreak; i < newStreak - 1; i++)
            {
                ApplyState(i, isGreen: true, isActive: false, animate: true);
                _currentStreak = i + 1;
                yield return new WaitForSeconds(StepDelay);
            }

            PromoteActiveItem(newStreak - 1);
            _currentStreak = newStreak;
        }

        private IEnumerator DoDecreaseAnimation(int newStreak)
        {
            HideCrown(_currentStreak - 1);

            for (var i = _currentStreak - 1; i >= newStreak; i--)
            {
                ApplyState(i, isGreen: false, isActive: false, animate: true);
                yield return new WaitForSeconds(StepDelay);
            }

            if (newStreak > 0)
                PromoteActiveItem(newStreak - 1);

            _currentStreak = newStreak;
        }

        /// <summary>Hạ item active hiện tại: bỏ crown, scale về 1f (vẫn giữ green).</summary>
        private void DemoteActiveItem()
        {
            int index = _currentStreak - 1;
            if (index < 0) return;

            HideCrown(index);
            _streakItems[index].transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.InBack)
                .SetLink(_streakItems[index].gameObject);
        }

        /// <summary>Nâng item thành active: green + scale 1.1f + show crown.</summary>
        private void PromoteActiveItem(int index)
        {
            _streakItems[index].DOColor(Color.green, 0.2f).SetLink(_streakItems[index].gameObject);
            _streakItems[index].transform.DOScale(Vector3.one * ActiveScale, 0.3f)
                .SetEase(Ease.OutBack)
                .SetLink(_streakItems[index].gameObject);
            _crownItems[index].DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetLink(_crownItems[index].gameObject);
        }

        private void HideCrown(int index)
        {
            if (index < 0 || index >= _crownItems.Length) return;
            _crownItems[index].DOScale(0f, 0.2f).SetLink(_crownItems[index].gameObject);
        }

        /// <summary>Set trạng thái 1 item (color + scale + crown), tween hoặc set tức thì.</summary>
        private void ApplyState(int index, bool isGreen, bool isActive, bool animate)
        {
            var color = isGreen ? Color.green : Color.white;
            var scale = isActive ? Vector3.one * ActiveScale : Vector3.one;
            var crownScale = isActive ? Vector3.one : Vector3.zero;

            if (animate)
            {
                _streakItems[index].DOColor(color, 0.2f).SetLink(_streakItems[index].gameObject);
                _streakItems[index].transform.DOScale(scale, 0.2f)
                    .SetEase(isGreen ? Ease.OutBack : Ease.InBack)
                    .SetLink(_streakItems[index].gameObject);
                _crownItems[index].DOScale(crownScale, 0.2f).SetLink(_crownItems[index].gameObject);
            }
            else
            {
                _streakItems[index].color = color;
                _streakItems[index].transform.localScale = scale;
                _crownItems[index].localScale = crownScale;
            }
        }
    }
}