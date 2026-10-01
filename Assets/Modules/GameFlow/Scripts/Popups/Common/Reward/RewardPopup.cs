using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/RewardPopup")]
    public class RewardPopup : PopupBase
    {
        private const int maxItemPerRow = 3;

        [SerializeField] private TMP_Text title;

        [Header("Parents")] [SerializeField] private HorizontalLayoutGroup row1;
        [SerializeField] private HorizontalLayoutGroup row2;
        [SerializeField] private HorizontalLayoutGroup rowMid;
        [SerializeField] private List<ItemType> secondRowItems = new()
            { ItemType.Booster1, ItemType.Booster2, ItemType.Booster3, ItemType.Booster4 };
        [Header("Prefab")] [SerializeField] private RewardItemUI rewardItemPrefab;

        [Inject] private readonly IRewardIconProvider _icons;

        [Header("Animation - Background")] [SerializeField]
        private float bgFadeDuration = 0.2f;

        [SerializeField] private Ease bgFadeEase = Ease.OutQuad;

        [Header("Animation - Elements")] [SerializeField]
        private float elementStartDelay = 0.05f;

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

        private RewardData[] _rewards;
        private readonly List<RectTransform> _itemRects = new();
        private readonly List<RewardFlySource> _flySources = new();
        private bool _userDismissed;

        private void Start()
        {
            foreach (var btn in closeButtons)
            {
                btn.onClick.AddListener(MarkUserDismissed);
            }
        }

        public override void SetOnHideComplete(System.Action callback)
        {
            _invokeCallbackOnHide = true;
            base.SetOnHideComplete(callback);
        }

        private void MarkUserDismissed()
        {
            Eject.GetService<IGameCoinData>()?.NotifyResourcesChanged();
            _userDismissed = true;

            _flySources.Clear();
            foreach (var rect in _itemRects)
            {
                _flySources.Add(RewardFlySource.Capture(rect));
            }

            RewardClaimFlyRunner.Reserve();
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

                PlayClaimFly();
            });
        }

        private void PlayClaimFly()
        {
            if (!_userDismissed)
                return;

            _userDismissed = false;
            RewardClaimFlyRunner.Play(_rewards, _flySources, _icons);
        }

        public void Setup(string titleString, float fontSize = 100, params RewardData[] rewards)
        {
            HideAllItems();

            RewardData[] merged = RewardMerger.Merge(rewards);

            _rewards = merged;
            _itemRects.Clear();

            title.text = titleString;
            title.fontSize = fontSize;

            ItemSize size = GetItemSize(merged.Length);
            SetSpacing(size);

            var secondRowCount = merged.Count(r => IsSecondRowItem(r.itemType));

            var defaultSize = GetItemSize(merged.Length - secondRowCount);
            var secondRowSize = ClampSize(GetItemSize(secondRowCount), defaultSize);

            bool isLessThan3 = merged.Length < 3;
            for (int i = 0; i < merged.Length; i++)
            {
                RewardItemUI item = GetItem(i);

                if (isLessThan3)
                {
                    item.transform.SetParent(rowMid.transform, false);
                }
                else
                {
                    item.transform.SetParent(IsSecondRowItem(merged[i].itemType) ? row2.transform : row1.transform, false);
                }

                SetupItem(item, merged[i], IsSecondRowItem(merged[i].itemType) ? secondRowSize : defaultSize);

                item.gameObject.SetActive(true);
                _itemRects.Add(item.IconRect);
            }

            rowMid.gameObject.SetActive(isLessThan3);
            row1.gameObject.SetActive(!isLessThan3);
            row2.gameObject.SetActive(!isLessThan3 && HasSecondRowItem(merged));

            PlayShowElements();
        }

        private void PlayShowElements()
        {
            KillElementTweens();
            CollectAnimTargets();

            foreach (var btn in closeButtons)
            {
                btn.interactable = false;
            }
            
            Sequence seq = DOTween.Sequence();
            float t = elementStartDelay;

            _gameAudio.PlaySfx(GameFlowSfx.RewardAppear);
            foreach (var target in animTargets)
            {
                target.localScale = Vector3.zero;
                seq.Insert(target == btnClaim.transform ? t + 1.5f : t, target.DOScale(1f, elementDuration).SetEase(showEase, showOvershoot));
                t += elementStagger;
            }
            
            seq.OnComplete(() =>
            {
                foreach (var btn in closeButtons)
                {
                    btn.interactable = true;
                }  
            });
        }

        private void CollectAnimTargets()
        {
            animTargets.Clear();
            if (title != null && title.gameObject.activeSelf) animTargets.Add(title.transform);
            if (rowMid != null && rowMid.gameObject.activeSelf) animTargets.Add(rowMid.transform);
            if (row1 != null && row1.gameObject.activeSelf) animTargets.Add(row1.transform);
            if (row2 != null && row2.gameObject.activeSelf) animTargets.Add(row2.transform);
            if (btnClaim != null && btnClaim.gameObject.activeSelf) animTargets.Add(btnClaim.transform);
        }

        private void HideElementsInstant()
        {
            if (title != null) title.transform.localScale = Vector3.zero;
            if (rowMid != null) rowMid.transform.localScale = Vector3.zero;
            if (row1 != null) row1.transform.localScale = Vector3.zero;
            if (row2 != null) row2.transform.localScale = Vector3.zero;
            if (btnClaim != null) btnClaim.transform.localScale = Vector3.zero;
        }

        private void KillElementTweens()
        {
            if (title != null) title.transform.DOKill();
            if (rowMid != null) rowMid.transform.DOKill();
            if (row1 != null) row1.transform.DOKill();
            if (row2 != null) row2.transform.DOKill();
            if (btnClaim != null) btnClaim.transform.DOKill();
        }

        private void SetupItem(RewardItemUI item, RewardData reward, ItemSize size)
        {
            if (reward.itemType == ItemType.Live)
            {
                int min = reward.amount;
                string timer = min < 60 ? min + "m" : min / 60 + "h";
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

        private bool IsSecondRowItem(ItemType type) => secondRowItems.Contains(type);

        private bool HasSecondRowItem(RewardData[] rewards)
        {
            foreach (var r in rewards)
                if (IsSecondRowItem(r.itemType))
                    return true;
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
            if (_icons != null)
                return _icons.GetIcon(itemType);
            return null;
        }

        private static ItemSize ClampSize(ItemSize size, ItemSize max) =>
            (ItemSize)Mathf.Min((int)size, (int)max);

        private ItemSize GetItemSize(int num)
        {
            if (num < 2) return ItemSize.large;
            if (num < 3) return ItemSize.medium;
            if (num < 10) return ItemSize.small;

            return ItemSize.medium;
        }

        private void SetSpacing(ItemSize itemSize)
        {
            if (itemSize == ItemSize.large) row1.spacing = row2.spacing = rowMid.spacing = 200;
            else if (itemSize == ItemSize.medium) row1.spacing = row2.spacing = rowMid.spacing = 100;
            else if (itemSize == ItemSize.small) row1.spacing = row2.spacing = rowMid.spacing = 50;
        }
    }
}