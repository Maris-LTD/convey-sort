using DG.Tweening;
using Games.Core.Ui;
using TMPro;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    [PopupPath("Leaderboard/Popups/FindOpponentPopup")]
    public class FindOpponentPopup : PopupBase
    {
        [Header("Find Opponent")]
        [SerializeField] private CanvasGroup contentGroup;
        [SerializeField] private RectTransform spinner;
        [SerializeField] private float rotateSpeed = 180f;
        [SerializeField] private float fadeDuration = 0.2f;

        [Header("Finding Progress")]
        [SerializeField] private TMP_Text findingText;
        [SerializeField] private float findDuration = 2.5f;
        [SerializeField] private string findingFormat = "Finding Opponent {0}/{1}";

        [SerializeField] private GameObject finding;
        [SerializeField] private GameObject loading;
        
        private int totalOpponents = 30;
        private float findElapsed;
        private int currentFound = -1;

        public void Setup(int total, bool matchmaking)
        {
            totalOpponents = Mathf.Max(1, total);
            finding.SetActive(matchmaking);
            loading.SetActive(!matchmaking);
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            content.localScale = Vector3.one;

            findElapsed = 0f;
            currentFound = -1;
            UpdateFindingText(0);

            if (contentGroup != null)
                contentGroup.alpha = 0f;

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(1f, fadeDuration));

            if (contentGroup != null)
                seq.Join(contentGroup.DOFade(1f, fadeDuration));
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            if (contentGroup != null)
                contentGroup.DOKill();

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(0f, fadeDuration));

            if (contentGroup != null)
                seq.Join(contentGroup.DOFade(0f, fadeDuration));

            seq.OnComplete(() => gameObject.SetActive(false));
        }

        private void Update()
        {
            if (!IsShowing)
                return;

            if (spinner != null)
                spinner.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);

            findElapsed += Time.deltaTime;
            float t = findDuration <= 0f ? 1f : Mathf.Clamp01(findElapsed / findDuration);
            UpdateFindingText(Mathf.CeilToInt(t * totalOpponents));
        }

        private void UpdateFindingText(int found)
        {
            if (findingText == null || found == currentFound)
                return;

            currentFound = found;
            findingText.text = string.Format(findingFormat, found, totalOpponents);
        }
    }
}
