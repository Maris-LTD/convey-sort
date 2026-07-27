using System;
using System.Collections.Generic;
using DG.Tweening;
using MNV;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    /// <summary>
    /// 1 hộp quà Daily Bonus: tự giữ Spine + nơi spawn reward + nút pick.
    /// Popup spawn prefab này và tự đăng ký sự kiện OnPicked.
    /// </summary>
    public class DailyBonusBoxUI : MonoBehaviour
    {
        private const string AnimIdle = "idle";
        private const string AnimOpen = "open";
        private const string AnimOpenIdle = "open-idle";

        [SerializeField] private Button pickButton;
        [SerializeField] private SkeletonGraphic skeleton;
        [SerializeField] private Transform openContent;     // parent spawn RewardItemUI
        [SerializeField] private float contentPopDuration = 0.25f;

        public event Action<DailyBonusBoxUI> OnPicked;

        // Các reward item đã spawn trong hộp (popup lấy ra để bay vào giữa màn hình).
        private readonly List<RewardItemUI> _spawned = new();
        public IReadOnlyList<RewardItemUI> SpawnedItems => _spawned;

        private void Awake()
        {
            pickButton.onClick.AddListener(() => OnPicked?.Invoke(this));
        }

        /// <summary>Reset về trạng thái đóng (idle), xóa reward cũ.</summary>
        public void SetClosed(bool interactable)
        {
            ClearContent();
            openContent.gameObject.SetActive(false);
            pickButton.interactable = interactable;

            EnsureInitialized();
            skeleton.AnimationState.SetAnimation(0, AnimIdle, true);
        }

        public void SetInteractable(bool value) => pickButton.interactable = value;

        /// <summary>Spawn reward động vào hộp (chưa hiện — chờ mở xong mới reveal).</summary>
        public void Fill(IReadOnlyList<RewardData> rewards, RewardItemUI prefab,
                         RewardSpriteConfig sprites, ItemSize size)
        {
            ClearContent();
            openContent.gameObject.SetActive(false);

            foreach (var reward in rewards)
            {
                RewardItemUI item = Instantiate(prefab, openContent);
                SetupItem(item, reward, sprites, size);
                item.gameObject.SetActive(true);
                _spawned.Add(item);
            }
        }

        /// <summary>Play "open" -> "open-idle"; reveal reward khi "open" xong. Trả duration "open".</summary>
        public float PlayOpen()
        {
            EnsureInitialized();

            var state = skeleton.AnimationState;
            var entry = state.SetAnimation(0, AnimOpen, false);
            state.AddAnimation(0, AnimOpenIdle, true, 0f);

            entry.Complete += _ => RevealContent();
            return entry.Animation.Duration;
        }

        private void RevealContent()
        {
            if (openContent.childCount == 0)
                return;

            openContent.gameObject.SetActive(true);
            openContent.localScale = Vector3.zero;
            openContent.DOScale(1f, contentPopDuration).SetEase(Ease.OutBack);
        }

        private static void SetupItem(RewardItemUI item, RewardData reward,
                                      RewardSpriteConfig sprites, ItemSize size)
        {
            Sprite sprite = sprites != null ? sprites.GetSprite(reward.itemType) : null;

            if (reward.itemType == ItemType.Live)
            {
                int min = reward.amount;
                string label = min < 60 ? min + "m" : min / 60 + "h";
                item.Setup(size, sprite, label);
            }
            else
            {
                item.Setup(size, sprite, reward.amount.ToString());
            }
        }

        private void EnsureInitialized()
        {
            if (skeleton != null && !skeleton.IsValid)
                skeleton.Initialize(false);
        }

        private void ClearContent()
        {
            _spawned.Clear();
            for (int i = openContent.childCount - 1; i >= 0; i--)
                Destroy(openContent.GetChild(i).gameObject);
        }
    }
}