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
        [SerializeField] private RectTransform rewardTarget;   // chỉ dùng khi flyRewardToCenter = true

        [Header("Rewards Items")]
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private RewardSpriteConfig spriteConfig;
        [SerializeField] private ItemSize itemSize = ItemSize.medium;

        [Header("Claim")]
        [SerializeField] private Button claimButton;
        [Tooltip("CanvasGroup của cả panel ClaimReward. Luôn giữ alpha = 1, KHÔNG fade " +
                 "vì rewardTarget nằm trong panel này -> fade sẽ làm mờ luôn quà.")]
        [SerializeField] private CanvasGroup claimGroup;
        [SerializeField] private float claimFadeDuration = 0.25f;

        [Header("Reveal timing")]
        [Tooltip("Nghỉ sau khi hộp trúng mở xong, trước khi lật các hộp còn lại.")]
        [SerializeField] private float winnerHold = 0.45f;
        [Tooltip("Nghỉ sau khi TẤT CẢ hộp đã mở xong, trước bước tiếp theo.")]
        [SerializeField] private float claimDelay = 0.4f;

        [Header("Fly to center (tuỳ chọn - video KHÔNG dùng)")]
        [SerializeField] private bool flyRewardToCenter;
        [SerializeField] private float moveDuration = 0.5f;
        [SerializeField] private Ease moveEase = Ease.InOutQuad;
        [SerializeField] private float claimItemScale = 1.6f;
        [SerializeField] private float itemSpacing = 220f;

        private readonly List<DailyBonusBoxUI> _boxes = new();
        private DailyBonusResult _result;
        private Action _onClaim;
        private bool _picked;
        private Coroutine _sequence;
        private Tween _claimTween;
        private CanvasGroup _claimButtonGroup;

        public override void Init()
        {
            claimButton.onClick.AddListener(OnClaimClicked);

            // Fade/scale RIÊNG cho nút claim. Không dùng claimGroup (CanvasGroup của cả
            // panel ClaimReward) vì rewardTarget nằm trong đó, fade sẽ làm mờ luôn quà.
            _claimButtonGroup = claimButton.GetComponent<CanvasGroup>();
            if (_claimButtonGroup == null)
                _claimButtonGroup = claimButton.gameObject.AddComponent<CanvasGroup>();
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

            _picked = false;
            boxesPanel.SetActive(true);
            claimRewardPanel.SetActive(false);
            ClearRewardTarget();

            claimButton.interactable = true;
            claimButton.gameObject.SetActive(false);
            _claimButtonGroup.alpha = 0f;
            if (claimGroup != null) claimGroup.alpha = 1f;   // panel luôn rõ, không bao giờ mờ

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
            // ---- 1. Hộp được chọn: phóng to, mở nắp, quà bung lên trên ----
            picked.Fill(_result.mainGifts, rewardItemPrefab, spriteConfig, itemSize);
            picked.MarkWinner();

            float openDur = picked.PlayOpen();
            yield return new WaitForSeconds(openDur + winnerHold);


            List<DailyBonusBoxUI> losers = new(_boxes.Count);
            foreach (var box in _boxes)
                if (box != picked) losers.Add(box);

            IReadOnlyList<RewardData> fillers = _result.fillerGifts;
            var single = new List<RewardData>(1);

            // Fill trước toàn bộ, để việc Instantiate không xen vào giữa lúc mở.
            for (int i = 0; i < losers.Count; i++)
            {
                single.Clear();
                if (fillers != null && fillers.Count > 0)
                    single.Add(fillers[i % fillers.Count]);   // lặp vòng: không bao giờ có hộp rỗng

                losers[i].Fill(single, rewardItemPrefab, spriteConfig, itemSize);
            }

            // Mở ĐỒNG THỜI trong cùng 1 frame.
            float openDurMax = 0f;
            float popDurMax  = 0f;
            for (int i = 0; i < losers.Count; i++)
            {
                losers[i].MarkLoser();
                openDurMax = Mathf.Max(openDurMax, losers[i].PlayOpen());
                popDurMax  = Mathf.Max(popDurMax,  losers[i].ContentPopDuration);
            }

            // ---- 3. Chờ TẤT CẢ mở xong + quà bung xong rồi mới đi tiếp ----
            if (losers.Count > 0)
                yield return new WaitForSeconds(openDurMax + popDurMax);

            yield return new WaitForSeconds(claimDelay);

            if (flyRewardToCenter)
                yield return MoveRewardToCenter(picked);

            ShowClaimButton();
            _sequence = null;
        }

        private void ShowClaimButton()
        {
            claimRewardPanel.SetActive(true);
            if (claimGroup != null) claimGroup.alpha = 1f;

            claimButton.gameObject.SetActive(true);

            // Chỉ fade/scale riêng cái nút, quà đã ở đích thì giữ nguyên độ rõ.
            _claimButtonGroup.alpha = 0f;
            claimButton.transform.localScale = Vector3.one * 0.85f;

            _claimTween?.Kill();
            _claimTween = DOTween.Sequence()
                .Join(_claimButtonGroup.DOFade(1f, claimFadeDuration))
                .Join(claimButton.transform.DOScale(1f, claimFadeDuration).SetEase(Ease.OutBack));
        }

        // Chỉ chạy khi bật flyRewardToCenter.
        private IEnumerator MoveRewardToCenter(DailyBonusBoxUI picked)
        {
            // Bật panel TRƯỚC rồi mới reparent: quà nằm trong hierarchy đang active,
            // giữ vị trí world (đang ở chỗ hộp) nên thấy rõ cả đường bay vào giữa.
            claimRewardPanel.SetActive(true);
            if (claimGroup != null) claimGroup.alpha = 1f;
            claimButton.gameObject.SetActive(false);

            IReadOnlyList<RewardItemUI> items = picked.SpawnedItems;
            int count = items.Count;
            if (count == 0 || rewardTarget == null) yield break;

            Sequence seq = DOTween.Sequence();
            for (int i = 0; i < count; i++)
            {
                Transform tr = items[i].transform;
                tr.SetParent(rewardTarget, true);   // giữ vị trí world -> đang ở chỗ hộp

                Vector3 offset = new Vector3((i - (count - 1) / 2f) * itemSpacing, 0f, 0f);
                Vector3 target = rewardTarget.position + offset;

                seq.Join(tr.DOMove(target, moveDuration).SetEase(moveEase));
                seq.Join(tr.DOScale(claimItemScale, moveDuration).SetEase(moveEase));
            }

            yield return seq.WaitForCompletion();

            boxesPanel.SetActive(false);   // ẩn boxes sau khi quà đã bay xong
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