using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    [PopupPath("UI/Popups/DailyBonusPopup")]
    public class DailyBonusPopup : PopupBase
    {
        [Header("Boxes (spawn từ prefab)")] [SerializeField]
        private DailyBonusBoxUI boxPrefab;

        [SerializeField] private Transform boxRoot;
        [SerializeField] private int boxCount = 9;

        [Header("Panels")] [SerializeField] private GameObject boxesPanel;
        [SerializeField] private GameObject claimRewardPanel;
        [SerializeField] private RectTransform rewardTarget;
        [SerializeField] private GameObject hiddenFadePanel;

        [Header("Rewards Items")] [SerializeField]
        private RewardItemUI rewardItemPrefab;

        [SerializeField] private RewardSpriteConfig spriteConfig;
        [SerializeField] private ItemSize itemSize = ItemSize.medium;

        [Header("Claim")] [SerializeField] private Button claimButton;
        [SerializeField] private Button panelClaimButton;
        [SerializeField] private CanvasGroup claimGroup;
        [SerializeField] private GameObject congratsText;
        [SerializeField] private float claimFadeDuration = 0.25f;

        [Header("Idle hint")] [SerializeField] private int idleHintBoxCount = 1;
        [SerializeField] private float idleHintIntervalMin = 1.5f;
        [SerializeField] private float idleHintIntervalMax = 3.5f;

        [Header("Reveal timing")] [SerializeField]
        private float winnerHold = 0.45f;

        [SerializeField] private float claimDelay = 0.4f;

        [SerializeField] private bool flyRewardToCenter;

        [Tooltip("Sfx phát khi quà bay tới center xong.")] [SerializeField]
        private int moveDoneSfx = DailyBonusSfx.RewardAppear;

        [SerializeField] private float moveDuration = 0.35f;
        [SerializeField] private float moveStagger = 0.1f;
        [SerializeField] private Ease moveEase = Ease.InOutQuad;
        [SerializeField] private Ease boxesFadeEase = Ease.InQuad;
        [SerializeField] private float claimItemScale = 1.6f;
        [SerializeField] private float itemGap = 40f;

        [Inject] private readonly IGameAudio _gameAudio;

        private readonly List<DailyBonusBoxUI> _boxes = new();
        private LayoutGroup _layoutGroup;
        private DailyBonusResult _result;
        private Action _onClaim;
        private bool _picked;
        private Coroutine _sequence;
        private Coroutine _idleHintLoop;
        private Tween _claimTween;
        private Tween _moveTween;
        private CanvasGroup _claimButtonGroup;
        private CanvasGroup _congratsGroup;
        private CanvasGroup _boxesGroup;
        private CanvasGroup _panelHiddenGroup;
        private bool _isClaim;

        public override void Init()
        {
            claimButton.onClick.AddListener(OnClaimClicked);
            panelClaimButton.onClick.AddListener(OnClaimClicked);
            _claimButtonGroup = GetOrAddGroup(claimButton.gameObject);
            _boxesGroup = GetOrAddGroup(boxesPanel);
            if (congratsText != null)
                _congratsGroup = GetOrAddGroup(congratsText);

            if (boxRoot != null)
                _layoutGroup = boxRoot.GetComponent<LayoutGroup>();

            if (hiddenFadePanel != null)
                _panelHiddenGroup = GetOrAddGroup(hiddenFadePanel);
        }

        private static CanvasGroup GetOrAddGroup(GameObject go)
        {
            CanvasGroup group = go.GetComponent<CanvasGroup>();
            return group != null ? group : go.AddComponent<CanvasGroup>();
        }

        public void Setup(DailyBonusResult result, Action onClaim)
        {
            _result = result;
            _onClaim = onClaim;
            _picked = false;
        }

        public override void Refresh()
        {
            if (_sequence != null)
            {
                StopCoroutine(_sequence);
                _sequence = null;
            }

            StopIdleHintLoop();
            _claimTween?.Kill();
            _moveTween?.Kill();

            _picked = false;
            if (_layoutGroup != null)
                _layoutGroup.enabled = true;
            _isClaim = false;
            hiddenFadePanel.SetActive(false);
            _panelHiddenGroup.alpha = 0f;

            boxesPanel.SetActive(true);
            _boxesGroup.alpha = 1f;
            claimRewardPanel.SetActive(false);
            ClearRewardTarget();

            claimButton.interactable = true;
            // Tap nền chỉ được phép claim SAU khi đã mở box (bật lại ở ShowClaimAndCongrats).
            // Trước đó mà bấm được thì user bị grant + đóng popup âm thầm khi chưa thấy quà.
            panelClaimButton.interactable = false;
            HideClaimAndCongrats();
            if (claimGroup != null) claimGroup.alpha = 1f;

            EnsureBoxes();
            foreach (var box in _boxes)
                box.ResetToClosed(true);

            StartIdleHintLoop();
        }

        private void StartIdleHintLoop()
        {
            StopIdleHintLoop();

            if (idleHintBoxCount > 0)
                _idleHintLoop = StartCoroutine(IdleHintLoop());
        }

        private void StopIdleHintLoop()
        {
            if (_idleHintLoop == null) return;

            StopCoroutine(_idleHintLoop);
            _idleHintLoop = null;
        }

        private IEnumerator IdleHintLoop()
        {
            List<DailyBonusBoxUI> closed = new(_boxes.Count);

            while (!_picked)
            {
                float wait = UnityEngine.Random.Range(idleHintIntervalMin, idleHintIntervalMax);
                yield return new WaitForSeconds(wait);

                if (_picked) break;

                closed.Clear();
                foreach (var box in _boxes)
                    if (box != null && box.IsClosed)
                        closed.Add(box);

                int n = Mathf.Min(idleHintBoxCount, closed.Count);
                for (int i = 0; i < n; i++)
                {
                    int j = UnityEngine.Random.Range(i, closed.Count);
                    (closed[i], closed[j]) = (closed[j], closed[i]);
                    closed[i].PlayIdleHint();
                }
            }

            _idleHintLoop = null;
        }

        private void EnsureBoxes()
        {
            if (NeedsRebuild())
            {
                foreach (var box in _boxes)
                    if (box != null)
                        Destroy(box.gameObject);
                _boxes.Clear();

                for (int i = 0; i < boxCount; i++)
                {
                    DailyBonusBoxUI box = Instantiate(boxPrefab, boxRoot);
                    box.OnPicked += HandlePicked;
                    _boxes.Add(box);
                }

                return;
            }

            RestoreBoxesToRoot();
        }

        private bool NeedsRebuild()
        {
            if (_boxes.Count != boxCount) return true;

            foreach (var box in _boxes)
                if (box == null)
                    return true;

            return false;
        }

        // RevealSequence kéo box thắng ra khỏi boxRoot (sang hiddenFadePanel) để nó nổi
        // trên lớp tối. Popup được cache & tái dùng, nên nếu không trả box về boxRoot thì
        // lần mở sau grid bị thiếu box (9 -> 8 -> 7...) và box cũ nằm trong hiddenFadePanel
        // sẽ hiện lại ở vị trí cũ, chồng lên box mới.
        private void RestoreBoxesToRoot()
        {
            for (int i = 0; i < _boxes.Count; i++)
            {
                Transform tr = _boxes[i].transform;

                if (tr.parent != boxRoot)
                    tr.SetParent(boxRoot, false);

                tr.SetSiblingIndex(i);
                tr.localScale = Vector3.one;
                tr.localRotation = Quaternion.identity;

                _boxes[i].gameObject.SetActive(true);
            }
        }

        private void HandlePicked(DailyBonusBoxUI picked)
        {
            if (_picked) return;
            _picked = true;

            StopIdleHintLoop();

            foreach (var box in _boxes)
                box.SetInteractable(false);

            if (_layoutGroup != null)
                _layoutGroup.enabled = false;
            _sequence = StartCoroutine(RevealSequence(picked));
        }

        private IEnumerator RevealSequence(DailyBonusBoxUI picked)
        {
            picked.Fill(_result.mainGifts, rewardItemPrefab, spriteConfig, itemSize);
            picked.MarkWinner();

            hiddenFadePanel.SetActive(true);
            _panelHiddenGroup.DOFade(1f, 0.3f);
            picked.transform.SetParent(hiddenFadePanel.transform, true);

            picked.PlayOpen();


            yield return new WaitForSeconds(picked.RevealSettleDuration + winnerHold);


            List<DailyBonusBoxUI> losers = new(_boxes.Count);
            foreach (var box in _boxes)
                if (box != picked)
                    losers.Add(box);

            IReadOnlyList<RewardData> fillers = _result.fillerGifts;
            var single = new List<RewardData>(1);

            for (int i = 0; i < losers.Count; i++)
            {
                single.Clear();
                if (fillers != null && fillers.Count > 0)
                    single.Add(fillers[i % fillers.Count]);

                losers[i].Fill(single, rewardItemPrefab, spriteConfig, itemSize);
            }


            float settleMax = 0f;
            for (int i = 0; i < losers.Count; i++)
            {
                losers[i].MarkLoser();
                losers[i].PlayOpen();
                settleMax = Mathf.Max(settleMax, losers[i].RevealSettleDuration);
            }

            if (losers.Count > 0)
                yield return new WaitForSeconds(settleMax);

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

            // Quà đã reveal xong: từ giờ tap nền = claim (thay cho hành vi đóng-không-claim cũ).
            panelClaimButton.interactable = true;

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


                float step = ItemWidth(items[i]) * claimItemScale + itemGap;
                Vector3 offset = rewardTarget.TransformVector((i - (count - 1) * 0.5f) * step, 0f, 0f);
                Vector3 target = rewardTarget.position + offset;

                float startAt = i * moveStagger;
                seq.Insert(startAt, tr.DOMove(target, moveDuration).SetEase(moveEase));
                seq.Insert(startAt, tr.DOScale(claimItemScale, moveDuration).SetEase(moveEase));
            }


            if (_boxesGroup != null)
                seq.Insert(0f, _boxesGroup.DOFade(0f, moveDuration).SetEase(boxesFadeEase));

            _moveTween = seq;
            yield return seq.WaitForCompletion();
            _moveTween = null;

            _gameAudio?.PlaySfx(moveDoneSfx);

            boxesPanel.SetActive(false);
        }

        private static float ItemWidth(RewardItemUI item)
        {
            return item.transform is RectTransform rect ? rect.rect.width : 0f;
        }

        private void OnClaimClicked()
        {
            if (_isClaim) return;
            
            _isClaim = true;
            claimButton.interactable = false;
            panelClaimButton.interactable = false;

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