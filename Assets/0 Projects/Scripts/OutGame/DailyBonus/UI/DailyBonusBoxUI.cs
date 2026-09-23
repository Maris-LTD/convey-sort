using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Economy;
using MNV;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    public class DailyBonusBoxUI : MonoBehaviour
    {
        private const string AnimIdle     = "idle";
        private const string AnimOpen     = "open";

        public enum BoxState { Closed, Winner, Loser }

        [Header("Refs")]
        [SerializeField] private Button pickButton;
        [SerializeField] private SkeletonGraphic skeleton;
        [SerializeField] private RectTransform visualRoot;   
        [SerializeField] private Transform openContent;     

        [Header("Content reveal")]
        [SerializeField, Range(0f, 1f)] private float revealAtOpenProgress = 0.35f;
        [SerializeField] private float contentPopDuration = 0.55f;
        [SerializeField] private float contentStartY = -70f;
        [SerializeField] private float contentRiseY = 90f;
        [SerializeField] private float contentStartScale = 0.15f;
        [SerializeField] private float contentEndScale   = 1f;
        [SerializeField] private Ease  contentRiseEase   = Ease.OutCubic;
        [SerializeField] private Ease  contentScaleEase  = Ease.OutCubic;
        [Tooltip("Khoảng cách ngang giữa các quà khi hộp có nhiều hơn 1 quà (case exception).")]
        [SerializeField] private float contentItemSpacing = 130f;

        [Header("Winner")]
        [SerializeField] private float winnerScale     = 1.25f;
        [SerializeField] private float winnerTweenDur  = 0.35f;

        [Header("Loser")]
        [SerializeField] private float loserScale     = 1f;
        [SerializeField] private float loserTweenDur  = 0.25f;

        public event Action<DailyBonusBoxUI> OnPicked;

        private readonly List<RewardItemUI> _spawned = new();
        public IReadOnlyList<RewardItemUI> SpawnedItems => _spawned;

        public BoxState State { get; private set; } = BoxState.Closed;

        public bool IsClosed => State == BoxState.Closed;


        public float RevealSettleDuration { get; private set; }

        private Vector3 _contentBasePos;
        private bool    _cachedBase;
        private Canvas  _sortCanvas;
        private Tween   _scaleTween, _contentTween;
        private Coroutine _idleHint;
        private Coroutine _reveal;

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
        }

        private void CacheContentBase()
        {
            if (_cachedBase || openContent == null) return;
            _contentBasePos = openContent.localPosition;
            _cachedBase = true;
        }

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
            StopIdleHint();
            StopReveal();
            StopAnimation();
        }


        public void PlayIdleHint()
        {
            if (!IsClosed || skeleton == null || _idleHint != null)
                return;

            EnsureInitialized();
            if (!skeleton.IsValid)
                return;

            _idleHint = StartCoroutine(IdleHintRoutine());
        }

        private IEnumerator IdleHintRoutine()
        {
            Spine.TrackEntry entry = skeleton.AnimationState.SetAnimation(0, AnimIdle, false);

            yield return new WaitForSeconds(entry.Animation.Duration);

            _idleHint = null;
            if (IsClosed)
                StopAnimation();
        }

        private void StopIdleHint()
        {
            if (_idleHint == null) return;

            StopCoroutine(_idleHint);
            _idleHint = null;
        }

        private void StopAnimation()
        {
            if (skeleton == null || !skeleton.IsValid) return;

            skeleton.AnimationState.ClearTracks();
            skeleton.Skeleton.SetToSetupPose();
            skeleton.AnimationState.Apply(skeleton.Skeleton);
            skeleton.LateUpdate();   
        }

        public void SetInteractable(bool value) => pickButton.interactable = value;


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

            LayoutSpawnedRow();
        }

      
        private void LayoutSpawnedRow()
        {
            int count = _spawned.Count;

            for (int i = 0; i < count; i++)
            {
                if (_spawned[i].transform is not RectTransform rect) continue;

                float x = (i - (count - 1) * 0.5f) * contentItemSpacing;
                rect.anchoredPosition = new Vector2(x, 0f);
            }
        }


        public void MarkWinner()
        {
            State = BoxState.Winner;
            

            _scaleTween?.Kill();
            _scaleTween = visualRoot.DOScale(winnerScale, winnerTweenDur).SetEase(Ease.OutBack);
        }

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


        public float PlayOpen()
        {
            EnsureInitialized();
            StopIdleHint();
            StopReveal();

            Spine.TrackEntry entry = skeleton.AnimationState.SetAnimation(0, AnimOpen, false);
            float openDuration = entry.Animation.Duration;
            float revealDelay  = openDuration * revealAtOpenProgress;

            RevealSettleDuration = revealDelay + contentPopDuration;

            _reveal = StartCoroutine(RevealRoutine(revealDelay));

            return Mathf.Max(openDuration, RevealSettleDuration);
        }

        private IEnumerator RevealRoutine(float delay)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            _reveal = null;
            RevealContent();
        }

        private void StopReveal()
        {
            if (_reveal == null) return;

            StopCoroutine(_reveal);
            _reveal = null;
        }

        private void RevealContent()
        {
            if (_spawned.Count == 0 || openContent == null) return;

            CacheContentBase();
            SetContentActive(true);
            openContent.SetAsLastSibling();  

            openContent.localScale    = Vector3.one * contentStartScale;
            openContent.localPosition = _contentBasePos + Vector3.up * contentStartY;

            _contentTween?.Kill();
            Sequence seq = DOTween.Sequence();
            seq.Join(openContent
                .DOScale(contentEndScale, contentPopDuration)
                .SetEase(contentScaleEase));
            seq.Join(openContent
                .DOLocalMoveY(_contentBasePos.y + contentRiseY, contentPopDuration)
                .SetEase(contentRiseEase));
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