using System;
using System.Collections.Generic;
using DG.Tweening;
using MNV;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    public class DailyBonusBoxUI : MonoBehaviour
    {
        private const string AnimOpen     = "open";
        private const string AnimOpenIdle = "open-idle";

        public enum BoxState { Closed, Winner, Loser }

        [Header("Refs")]
        [SerializeField] private Button pickButton;
        [SerializeField] private SkeletonGraphic skeleton;
        [SerializeField] private RectTransform visualRoot;   // child chứa skeleton + openContent. KHÔNG phải root box
        [SerializeField] private Transform openContent;      // parent spawn RewardItemUI (đặt phía TRÊN hộp)

        [Header("Content pop")]
        [SerializeField] private float contentPopDuration = 0.28f;
        [SerializeField] private float contentRiseY       = 40f;

        [Header("Winner")]
        [SerializeField] private float winnerScale     = 1.25f;
        [SerializeField] private float winnerTweenDur  = 0.35f;

        [Header("Loser")]
        [Tooltip("Để 1 = không thu nhỏ. Hộp thua KHÔNG bị làm mờ, luôn nhìn rõ.")]
        [SerializeField] private float loserScale     = 1f;
        [SerializeField] private float loserTweenDur  = 0.25f;

        public event Action<DailyBonusBoxUI> OnPicked;

        private readonly List<RewardItemUI> _spawned = new();
        public IReadOnlyList<RewardItemUI> SpawnedItems => _spawned;

        public BoxState State { get; private set; } = BoxState.Closed;

        /// <summary>Thời lượng anim bung quà, để caller cộng vào thời gian chờ.</summary>
        public float ContentPopDuration => contentPopDuration;

        private Vector3 _contentBasePos;
        private bool    _cachedBase;
        private Canvas  _sortCanvas;
        private Tween   _scaleTween, _contentTween;
        private Spine.TrackEntry _openEntry;

        private void Awake()
        {
            if (visualRoot == null) visualRoot = transform as RectTransform;

            pickButton.onClick.AddListener(() =>
            {
                if (State != BoxState.Closed) return;
                OnPicked?.Invoke(this);
            });

            if (openContent == transform || openContent == visualRoot)
                Debug.LogError($"[{name}] openContent đang trỏ vào root/visualRoot của box. " +
                               "Phải gán 1 child riêng (OpenContent) để spawn reward.", this);

            CacheContentBase();
        }

        private void OnDestroy()
        {
            KillTweens();
            if (_openEntry != null) _openEntry.Complete -= HandleOpenComplete;
        }

        private void CacheContentBase()
        {
            if (_cachedBase || openContent == null) return;
            _contentBasePos = openContent.localPosition;
            _cachedBase = true;
        }

        // ---------------------------------------------------------------- reset

        /// <summary>Trả box về trạng thái đóng hoàn toàn (scale, alpha, glow, content).</summary>
        public void ResetToClosed(bool interactable)
        {
            KillTweens();
            ClearContent();
            SetContentActive(false);

            State = BoxState.Closed;
            pickButton.interactable = interactable;

            visualRoot.localScale = Vector3.one;
            SetSkeletonAlpha(1f);

            CacheContentBase();
            if (openContent != null)
            {
                openContent.localPosition = _contentBasePos;
                openContent.localScale = Vector3.one;
            }

            EnsureInitialized();
            StopAnimation();
        }

        /// <summary>Hộp chưa mở: không chạy anim nào, đứng yên ở setup pose.</summary>
        private void StopAnimation()
        {
            if (_openEntry != null)
            {
                _openEntry.Complete -= HandleOpenComplete;
                _openEntry = null;
            }

            if (skeleton == null || !skeleton.IsValid) return;

            skeleton.AnimationState.ClearTracks();
            skeleton.Skeleton.SetToSetupPose();
            skeleton.AnimationState.Apply(skeleton.Skeleton);
            skeleton.LateUpdate();   // rebuild mesh ngay, tránh giữ frame cuối của anim trước
        }

        public void SetInteractable(bool value) => pickButton.interactable = value;

        // ---------------------------------------------------------------- fill

        public void Fill(IReadOnlyList<RewardData> rewards, RewardItemUI prefab,
                         RewardSpriteConfig sprites, ItemSize size)
        {
            ClearContent();
            SetContentActive(false);

            if (rewards == null) return;

            foreach (var reward in rewards)
            {
                RewardItemUI item = Instantiate(prefab, openContent);
                SetupItem(item, reward, sprites, size);
                item.gameObject.SetActive(true);
                _spawned.Add(item);
            }
        }


        public void MarkWinner()
        {
            State = BoxState.Winner;
            

            _scaleTween?.Kill();
            _scaleTween = visualRoot.DOScale(winnerScale, winnerTweenDur).SetEase(Ease.OutBack);
        }

        /// <summary>Các hộp còn lại: mở ra bình thường, KHÔNG làm mờ - phải nhìn rõ cả hộp và quà.</summary>
        public void MarkLoser()
        {
            State = BoxState.Loser;

            if (Mathf.Approximately(loserScale, 1f)) return;

            _scaleTween?.Kill();
            _scaleTween = visualRoot.DOScale(loserScale, loserTweenDur).SetEase(Ease.OutQuad);
        }

        private void SetSkeletonAlpha(float alpha)
        {
            if (skeleton == null) return;

            Color c = skeleton.color;
            c.a = alpha;
            skeleton.color = c;
        }

        // ---------------------------------------------------------------- open

        /// <summary>Chạy anim mở nắp. Trả về thời lượng anim để caller chờ.</summary>
        public float PlayOpen()
        {
            EnsureInitialized();

            if (_openEntry != null) _openEntry.Complete -= HandleOpenComplete;

            var state = skeleton.AnimationState;
            _openEntry = state.SetAnimation(0, AnimOpen, false);
            state.AddAnimation(0, AnimOpenIdle, true, 0f);

            _openEntry.Complete += HandleOpenComplete;
            return _openEntry.Animation.Duration;
        }

        private void HandleOpenComplete(Spine.TrackEntry entry)
        {
            entry.Complete -= HandleOpenComplete;
            RevealContent();
        }

        private void RevealContent()
        {
            if (_spawned.Count == 0 || openContent == null) return;

            CacheContentBase();
            SetContentActive(true);

            openContent.localScale    = Vector3.zero;
            openContent.localPosition = _contentBasePos;

            _contentTween?.Kill();
            Sequence seq = DOTween.Sequence();
            seq.Join(openContent.DOScale(1f, contentPopDuration).SetEase(Ease.OutBack));
            seq.Join(openContent
                .DOLocalMoveY(_contentBasePos.y + contentRiseY, contentPopDuration)
                .SetEase(Ease.OutCubic));
            _contentTween = seq;
        }



        private void SetContentActive(bool value)
        {
            if (openContent == null || openContent == transform) return;
            openContent.gameObject.SetActive(value);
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

        private void KillTweens()
        {
            _scaleTween?.Kill();
            _contentTween?.Kill();
            _scaleTween = _contentTween = null;
        }

        private void ClearContent()
        {
            foreach (var item in _spawned)
                if (item != null) Destroy(item.gameObject);

            _spawned.Clear();
        }
    }
}