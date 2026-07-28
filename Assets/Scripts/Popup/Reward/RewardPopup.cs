using System.Collections.Generic;
using System.Linq;
using BallSort;
using DG.Tweening;
using Electron.Eject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    [PopupPath("UI/Popups/RewardPopup")]
    public class RewardPopup : PopupBase
    {
        private const int maxItemPerRow = 3;

        [SerializeField] private TMP_Text title;

        [Header("Parents")]
        [SerializeField] private HorizontalLayoutGroup row1;
        [SerializeField] private HorizontalLayoutGroup row2;
        [SerializeField] private HorizontalLayoutGroup row3;

        [Header("Prefab")]
        [SerializeField] private RewardItemUI rewardItemPrefab;

        [Header("Config")]
        [SerializeField] private RewardSpriteConfig spriteConfig;

        [Header("Animation - Background")]
        [SerializeField] private float bgFadeDuration = 0.2f;
        [SerializeField] private Ease bgFadeEase = Ease.OutQuad;

        [Header("Animation - Elements")]
        [SerializeField] private float elementStartDelay = 0.05f;
        [SerializeField] private float elementDuration = 0.3f;
        [SerializeField] private float elementStagger = 0.07f;
        [SerializeField] private Ease showEase = Ease.OutBack;
        [SerializeField] private float showOvershoot = 1.7f;
        [SerializeField] private Ease hideEase = Ease.InBack;

        private readonly List<RewardItemUI> itemPool = new();
        private readonly List<Transform> animTargets = new();

        [SerializeField] private Button btnClaim;

        private const string NoAdsString = "No Ads";

        [Inject] private readonly IGameAudio _gameAudio;
        
        private void Start()
        {
            btnClaim.onClick.AddListener(() =>
            {
                UserData.CallALlEvent();
            });
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            content.localScale = Vector3.one;
            HideElementsInstant();
            KillElementTweens();

            bgCanvasGroup.DOKill();
            bgCanvasGroup.alpha = 0f;
            bgCanvasGroup.DOFade(1f, bgFadeDuration).SetEase(bgFadeEase);
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            KillElementTweens();
            bgCanvasGroup.DOKill();
            CollectAnimTargets();

            Sequence seq = DOTween.Sequence();
            float t = 0f;
            foreach (var target in animTargets)
            {
                seq.Insert(t, target.DOScale(0f, elementDuration).SetEase(hideEase));
                t += elementStagger;
            }

            float bgStart = animTargets.Count > 0 ? t - elementStagger + elementDuration : 0f;
            seq.Insert(bgStart, bgCanvasGroup.DOFade(0f, bgFadeDuration).SetEase(bgFadeEase));

            seq.OnComplete(() =>
            {
                gameObject.SetActive(false);
                if (_invokeCallbackOnHide)
                {
                    _onHideComplete?.Invoke();
                    _invokeCallbackOnHide = false;
                }
                _onHideComplete = null;
            });
        }

        public void Setup(string titleString, params RewardData[] rewards)
        {
            HideAllItems();

            title.text = titleString;

            if (rewards.Length <= 2)
                SetupCentered(rewards);
            else
                SetupRows(rewards);

            PlayShowElements();
        }

        private void SetupCentered(RewardData[] rewards)
        {
            row1.gameObject.SetActive(false);
            row2.gameObject.SetActive(false);
            if (row3 != null) row3.gameObject.SetActive(true);

            ItemSize size = GetItemSize(rewards.Length);
            SetSpacing(size);

            Transform parent = (row3 != null ? row3 : row1).transform;

            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);
                item.transform.SetParent(parent, false);
                SetupItem(item, rewards[i], size);
                item.gameObject.SetActive(true);
            }
        }

        private void SetupRows(RewardData[] rewards)
        {
            if (row3 != null) row3.gameObject.SetActive(false);

            ItemSize size = GetItemSize(rewards.Length);
            SetSpacing(size);

            int boosterCount = rewards.Count(r => IsBooster(r.itemType));
            int defaultCount = rewards.Length - boosterCount;

            ItemSize boosterSize = GetItemSize(boosterCount);
            ItemSize defaultSize = GetItemSize(defaultCount);

            if (boosterCount < defaultCount)
                boosterSize = defaultSize;

            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);
                bool isBooster = IsBooster(rewards[i].itemType);

                item.transform.SetParent(isBooster ? row2.transform : row1.transform, false);
                SetupItem(item, rewards[i], isBooster ? boosterSize : defaultSize);

                item.gameObject.SetActive(true);
            }

            row1.gameObject.SetActive(true);
            row2.gameObject.SetActive(HasBooster(rewards));
        }

        private void PlayShowElements()
        {
            KillElementTweens();
            CollectAnimTargets();

            Sequence seq = DOTween.Sequence();
            float t = elementStartDelay;
            
            _gameAudio.Play(SfxId.RewardAppear);
            foreach (var target in animTargets)
            {
                target.localScale = Vector3.zero;
                seq.Insert(t, target.DOScale(1f, elementDuration).SetEase(showEase, showOvershoot));
                t += elementStagger;
            }
        }

        private void CollectAnimTargets()
        {
            animTargets.Clear();
            if (title != null && title.gameObject.activeSelf) animTargets.Add(title.transform);
            if (row1 != null && row1.gameObject.activeSelf) animTargets.Add(row1.transform);
            if (row2 != null && row2.gameObject.activeSelf) animTargets.Add(row2.transform);
            if (row3 != null && row3.gameObject.activeSelf) animTargets.Add(row3.transform);
            if (btnClaim != null && btnClaim.gameObject.activeSelf) animTargets.Add(btnClaim.transform);
        }

        private void HideElementsInstant()
        {
            if (title != null) title.transform.localScale = Vector3.zero;
            if (row1 != null) row1.transform.localScale = Vector3.zero;
            if (row2 != null) row2.transform.localScale = Vector3.zero;
            if (row3 != null) row3.transform.localScale = Vector3.zero;
            if (btnClaim != null) btnClaim.transform.localScale = Vector3.zero;
        }

        private void KillElementTweens()
        {
            if (title != null) title.transform.DOKill();
            if (row1 != null) row1.transform.DOKill();
            if (row2 != null) row2.transform.DOKill();
            if (row3 != null) row3.transform.DOKill();
            if (btnClaim != null) btnClaim.transform.DOKill();
        }

        private void SetupItem(RewardItemUI item, RewardData reward, ItemSize size)
        {
            if (reward.itemType == ItemType.Live)
            {
                int min = reward.amount;
                string timer = min < 60 ? min + "h" : min / 60 + "h";
                item.Setup(size, GetSprite(reward.itemType), timer);
            }
            else if (reward.itemType == ItemType.RemoveAds)
            {
                item.Setup(size, GetSprite(reward.itemType), NoAdsString);
            }
            else
            {
                item.Setup(size, GetSprite(reward.itemType), reward.amount.ToString());
            }
        }

        private static bool IsBooster(ItemType type) =>
            type is ItemType.Booster1 or ItemType.Booster2 or ItemType.Booster3 or ItemType.Booster4;

        private static bool HasBooster(RewardData[] rewards)
        {
            foreach (var r in rewards)
                if (IsBooster(r.itemType)) return true;
            return false;
        }

        private RewardItemUI GetItem(int index)
        {
            if (index < itemPool.Count)
                return itemPool[index];

            RewardItemUI item = Instantiate(rewardItemPrefab);

            item.gameObject.SetActive(false);

            itemPool.Add(item);

            return item;
        }

        private void HideAllItems()
        {
            foreach (var item in itemPool)
            {
                item.gameObject.SetActive(false);
            }
        }

        private Sprite GetSprite(ItemType itemType)
        {
            if (spriteConfig != null)
                return spriteConfig.GetSprite(itemType);
            return null;
        }

        private ItemSize GetItemSize(int num)
        {
            if (num < 2) return ItemSize.large;
            if(num < 3) return ItemSize.medium;
            if(num < 10) return ItemSize.small;

            return ItemSize.medium;
        }

        private void SetSpacing(ItemSize itemSize)
        {
            float spacing = itemSize == ItemSize.large ? 200 : itemSize == ItemSize.medium ? 100 : 50;
            row1.spacing = spacing;
            row2.spacing = spacing;
            if (row3 != null) row3.spacing = spacing;
        }
    }
}