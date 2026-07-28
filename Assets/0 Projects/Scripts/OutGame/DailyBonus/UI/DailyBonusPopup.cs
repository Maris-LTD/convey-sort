using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    [PopupPath("UI/Popups/DailyBonusPopup")]
    public class DailyBonusPopup : PopupBase
    {
        [Header("Boxes (spawn từ prefab)")]
        [SerializeField] private DailyBonusBoxUI boxPrefab;
        [SerializeField] private Transform boxRoot;
        [SerializeField] private int boxCount = 9;

        [Header("Panels")]
        [SerializeField] private GameObject boxesPanel;
        [SerializeField] private GameObject claimRewardPanel;
        [SerializeField] private RectTransform rewardTarget;  

        [Header("Rewards Items")]
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private RewardSpriteConfig spriteConfig;
        [SerializeField] private ItemSize itemSize = ItemSize.medium;

        [Header("Claim")]
        [SerializeField] private Button claimButton;
        [SerializeField] private CanvasGroup claimGroup;
        [Tooltip("Chữ Congratulations. Chỉ hiện SAU khi quà đã bay tới giữa.")]
        [SerializeField] private GameObject congratsText;
        [SerializeField] private float claimFadeDuration = 0.25f;

        [Header("Reveal timing")]
        [SerializeField] private float winnerHold = 0.45f;
        [SerializeField] private float claimDelay = 0.4f;

        [SerializeField] private bool flyRewardToCenter;
        [SerializeField] private float moveDuration = 0.5f;
        [SerializeField] private Ease moveEase = Ease.InOutQuad;
        [Tooltip("Ease của việc panel boxes mờ dần trong lúc quà bay vào giữa.")]
        [SerializeField] private Ease boxesFadeEase = Ease.InQuad;
        [SerializeField] private float claimItemScale = 1.6f;
        [SerializeField] private float itemSpacing = 220f;

        private readonly List<DailyBonusBoxUI> _boxes = new();
        private DailyBonusResult _result;
        private Action _onClaim;
        private bool _picked;
        private Coroutine _sequence;
        private Tween _claimTween;
        private Tween _moveTween;
        private CanvasGroup _claimButtonGroup;
        private CanvasGroup _congratsGroup;
        private CanvasGroup _boxesGroup;

        public override void Init()
        {
            claimButton.onClick.AddListener(OnClaimClicked);

            _claimButtonGroup = GetOrAddGroup(claimButton.gameObject);
            _boxesGroup       = GetOrAddGroup(boxesPanel);
            if (congratsText != null)
                _congratsGroup = GetOrAddGroup(congratsText);
        }

        private static CanvasGroup GetOrAddGroup(GameObject go)
        {
            CanvasGroup group = go.GetComponent<CanvasGroup>();
            return group != null ? group : go.AddComponent<CanvasGroup>();
        }

        public void Setup(DailyBonusResult result, Action onClaim)
        {
            _result  = result;
            _onClaim = onClaim;
            _picked  = false;
        }

        public override void Refresh()
        {
            if (_sequence != null) { StopCoroutine(_sequence); _sequence = null; }
            _claimTween?.Kill();
            _moveTween?.Kill();    

            _picked = false;
            boxesPanel.SetActive(true);
            _boxesGroup.alpha = 1f;         // reset: lượt trước đã fade về 0
            claimRewardPanel.SetActive(false);
            ClearRewardTarget();

            claimButton.interactable = true;
            HideClaimAndCongrats();
            if (claimGroup != null) claimGroup.alpha = 1f;  

            EnsureBoxes();
            foreach (var box in _boxes)
                box.ResetToClosed(true);
        }

        private void EnsureBoxes()
        {
            if (_boxes.Count == boxCount) return;

            foreach (var box in _boxes)
                if (box != null) Destroy(box.gameObject);
            _boxes.Clear();

            for (int i = 0; i < boxCount; i++)
            {
                DailyBonusBoxUI box = Instantiate(boxPrefab, boxRoot);
                box.OnPicked += HandlePicked;
                _boxes.Add(box);
            }
        }

        private void HandlePicked(DailyBonusBoxUI picked)
        {
            if (_picked) return;
            _picked = true;

            foreach (var box in _boxes)
                box.SetInteractable(false);

            _sequence = StartCoroutine(RevealSequence(picked));
        }

        private IEnumerator RevealSequence(DailyBonusBoxUI picked)
        {
            picked.Fill(_result.mainGifts, rewardItemPrefab, spriteConfig, itemSize);
            picked.MarkWinner();

            float openDur = picked.PlayOpen();
            yield return new WaitForSeconds(openDur + winnerHold);


            List<DailyBonusBoxUI> losers = new(_boxes.Count);
            foreach (var box in _boxes)
                if (box != picked) losers.Add(box);

            IReadOnlyList<RewardData> fillers = _result.fillerGifts;
            var single = new List<RewardData>(1);

            for (int i = 0; i < losers.Count; i++)
            {
                single.Clear();
                if (fillers != null && fillers.Count > 0)
                    single.Add(fillers[i % fillers.Count]);

                losers[i].Fill(single, rewardItemPrefab, spriteConfig, itemSize);
            }

            float openDurMax = 0f;
            float popDurMax  = 0f;
            for (int i = 0; i < losers.Count; i++)
            {
                losers[i].MarkLoser();
                openDurMax = Mathf.Max(openDurMax, losers[i].PlayOpen());
                popDurMax  = Mathf.Max(popDurMax,  losers[i].ContentPopDuration);
            }

            
            if (losers.Count > 0)
                yield return new WaitForSeconds(openDurMax + popDurMax);

            yield return new WaitForSeconds(claimDelay);

            if (flyRewardToCenter)
                yield return MoveRewardToCenter(picked);

            ShowClaimAndCongrats();
            _sequence = null;
        }

       
        private void HideClaimAndCongrats()
        {
            claimButton.gameObject.SetActive(false);
            _claimButtonGroup.alpha = 0f;

            if (congratsText == null) return;

            congratsText.SetActive(false);
            if (_congratsGroup != null) _congratsGroup.alpha = 0f;
        }

       
        private void ShowClaimAndCongrats()
        {
            claimRewardPanel.SetActive(true);
            if (claimGroup != null) claimGroup.alpha = 1f;

            _claimTween?.Kill();
            Sequence seq = DOTween.Sequence();

            
            if (congratsText != null)
            {
                congratsText.SetActive(true);
                congratsText.transform.localScale = Vector3.one * 0.85f;

                if (_congratsGroup != null)
                {
                    _congratsGroup.alpha = 0f;
                    seq.Join(_congratsGroup.DOFade(1f, claimFadeDuration));
                }

                seq.Join(congratsText.transform.DOScale(1f, claimFadeDuration).SetEase(Ease.OutBack));
            }

            claimButton.gameObject.SetActive(true);
            _claimButtonGroup.alpha = 0f;
            claimButton.transform.localScale = Vector3.one * 0.85f;

            seq.Join(_claimButtonGroup.DOFade(1f, claimFadeDuration));
            seq.Join(claimButton.transform.DOScale(1f, claimFadeDuration).SetEase(Ease.OutBack));

            _claimTween = seq;
        }

       
        private IEnumerator MoveRewardToCenter(DailyBonusBoxUI picked)
        {
            
            claimRewardPanel.SetActive(true);
            if (claimGroup != null) claimGroup.alpha = 1f;
            HideClaimAndCongrats();

            IReadOnlyList<RewardItemUI> items = picked.SpawnedItems;
            int count = items.Count;
            if (count == 0 || rewardTarget == null) yield break;

            Sequence seq = DOTween.Sequence();
            for (int i = 0; i < count; i++)
            {
                Transform tr = items[i].transform;
                tr.SetParent(rewardTarget, true);

                Vector3 offset = new Vector3((i - (count - 1) / 2f) * itemSpacing, 0f, 0f);
                Vector3 target = rewardTarget.position + offset;

                seq.Join(tr.DOMove(target, moveDuration).SetEase(moveEase));
                seq.Join(tr.DOScale(claimItemScale, moveDuration).SetEase(moveEase));
            }


            if (_boxesGroup != null)
                seq.Join(_boxesGroup.DOFade(0f, moveDuration).SetEase(boxesFadeEase));

            _moveTween = seq;
            yield return seq.WaitForCompletion();
            _moveTween = null;

            boxesPanel.SetActive(false);
        }

        private void OnClaimClicked()
        {
            claimButton.interactable = false;
            _onClaim?.Invoke();
            Hide();
        }

        private void ClearRewardTarget()
        {
            if (rewardTarget == null) return;
            for (int i = rewardTarget.childCount - 1; i >= 0; i--)
                Destroy(rewardTarget.GetChild(i).gameObject);
        }
    }
}