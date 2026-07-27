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
        [SerializeField] private DailyBonusBoxUI boxPrefab;   // 1 prefab hộp
        [SerializeField] private Transform boxRoot;           // parent (nên có GridLayoutGroup)
        [SerializeField] private int boxCount = 9;            // = 1 quà chính + 8 filler

        [Header("Panels")]
        [SerializeField] private GameObject boxesPanel;        // panel chứa 9 hộp
        [SerializeField] private GameObject claimRewardPanel;  // panel claim ở giữa
        [SerializeField] private RectTransform rewardTarget;   // vị trí quà bay tới (giữa màn hình)

        [Header("Rewards Items")]
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private RewardSpriteConfig spriteConfig;
        [SerializeField] private ItemSize itemSize = ItemSize.medium;

        [Header("Claim")]
        [SerializeField] private Button claimButton;

        [Header("Reveal")]
        [SerializeField] private float revealStagger = 0.12f;
        [SerializeField] private float claimDelay = 0.2f;

        [Header("Move to center")]
        [SerializeField] private float moveDuration = 0.5f;
        [SerializeField] private Ease moveEase = Ease.InOutQuad;
        [SerializeField] private float claimItemScale = 1.6f;
        [SerializeField] private float itemSpacing = 220f; // khoảng cách khi có 2 quà (ngoại lệ)

        private readonly List<DailyBonusBoxUI> _boxes = new();
        private DailyBonusResult _result;
        private Action _onClaim;
        private bool _picked;

        public override void Init()
        {
            claimButton.onClick.AddListener(OnClaimClicked);
        }

        public void Setup(DailyBonusResult result, Action onClaim)
        {
            _result = result;
            _onClaim = onClaim;
            _picked = false;
        }

        // Chạy trong PopupBase.Show() SAU khi gameObject đã active -> SkeletonGraphic
        // mới init/render đúng (set animation lúc inactive sẽ bị OnEnable reset).
        public override void Refresh()
        {
            boxesPanel.SetActive(true);
            claimRewardPanel.SetActive(false);
            ClearRewardTarget();

            EnsureBoxes();
            foreach (var box in _boxes)
                box.SetClosed(true);
        }

        /// <summary>Spawn boxCount hộp từ prefab vào boxRoot (chỉ lần đầu), tự đăng ký pick.</summary>
        private void EnsureBoxes()
        {
            if (_boxes.Count == boxCount)
                return;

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

            StartCoroutine(RevealSequence(picked));
        }

        private IEnumerator RevealSequence(DailyBonusBoxUI picked)
        {
            // 1) Hộp được pick -> quà chính (rigged).
            picked.Fill(_result.mainGifts, rewardItemPrefab, spriteConfig, itemSize);
            float openDur = picked.PlayOpen();
            yield return new WaitForSeconds(openDur);

            // 2) 8 hộp còn lại -> filler (đã shuffle), cho người chơi xem.
            int fillerIdx = 0;
            foreach (var box in _boxes)
            {
                if (box == picked) continue;

                var reward = new List<RewardData>();
                if (fillerIdx < _result.fillerGifts.Count)
                    reward.Add(_result.fillerGifts[fillerIdx++]);

                box.Fill(reward, rewardItemPrefab, spriteConfig, itemSize);
                box.PlayOpen();
                yield return new WaitForSeconds(revealStagger);
            }

            // 3) Quà chính bay từ hộp vào giữa màn hình, chuyển sang panel claim.
            yield return new WaitForSeconds(claimDelay);
            yield return MoveRewardToCenter(picked);
        }

        private IEnumerator MoveRewardToCenter(DailyBonusBoxUI picked)
        {
            claimRewardPanel.SetActive(true);
            claimButton.gameObject.SetActive(false);

            IReadOnlyList<RewardItemUI> items = picked.SpawnedItems;
            int count = items.Count;

            Sequence seq = DOTween.Sequence();
            for (int i = 0; i < count; i++)
            {
                Transform tr = items[i].transform;
                tr.SetParent(rewardTarget, true); // giữ vị trí world -> đang ở chỗ hộp

                Vector3 offset = new Vector3((i - (count - 1) / 2f) * itemSpacing, 0f, 0f);
                Vector3 target = rewardTarget.position + offset;

                seq.Join(tr.DOMove(target, moveDuration).SetEase(moveEase));
                seq.Join(tr.DOScale(claimItemScale, moveDuration).SetEase(moveEase));
            }

            yield return seq.WaitForCompletion();

            boxesPanel.SetActive(false);       // ẩn boxes sau khi quà đã bay xong
            claimButton.gameObject.SetActive(true);
        }

        private void OnClaimClicked()
        {
            claimButton.interactable = false;
            _onClaim?.Invoke();
            Hide();
        }

        private void ClearRewardTarget()
        {
            for (int i = rewardTarget.childCount - 1; i >= 0; i--)
                Destroy(rewardTarget.GetChild(i).gameObject);
        }
    }
}