using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;
using PurchaseWhere = Games.Core.Economy.PurchaseWhere;

namespace MNV
{
    [PopupPath("UI/Popups/MiniShop")]
    public class MiniShopPopup : PopupBase
    {
        [SerializeField] private Button moreOfferButton;
        [SerializeReference] private IMiniShopPackProvider miniShopPackProvider;

        [SerializeField] private float xOffset;
        [SerializeField] private float delay;
        [SerializeField] private float sweepDuration;
        [SerializeField] private AnimationCurve curve;
        [SerializeField] private ScrollRect scrollRect;

        [Header("Spacing")] [SerializeField] private List<SpacingGroup> spacingGroups;

        [Inject] private readonly IIapService _iapService;

        private CanvasGroup _contentCanvasGroup;
        private bool _isFullShown;

        private List<ShopItem> _allItems;
        private readonly List<ShopItem> _validItems = new();
        private readonly List<ShopItem> _showedItems = new();

        protected override void Awake()
        {
            _contentCanvasGroup = content.GetComponent<CanvasGroup>();
            if (_contentCanvasGroup == null)
            {
                _contentCanvasGroup = content.gameObject.AddComponent<CanvasGroup>();
            }

            base.Awake();

            _allItems = GetComponentsInChildren<ShopItem>(true).ToList();
            _allItems.ForEach(item => item.SetOfferWhere(PurchaseWhere.MiniShop));
            moreOfferButton.onClick.AddListener(OnMoreOfferClicked);
        }

        private void OnEnable()
        {
            SetupInitialPacks();
        }

        public void SetOnClose(System.Action callback)
        {
            _onHideComplete = callback;
            _invokeCallbackOnHide = true;
        }

        private void SetupInitialPacks()
        {
            _isFullShown = false;
            _showedItems.Clear();

            _allItems.ForEach(x => x.gameObject.SetActive(false));

            _validItems.Clear();
            _validItems.AddRange(_allItems.Where(x => x.ValidateShow()));

            var initialPackIds = miniShopPackProvider.GetInitialPackIds(_validItems);

            foreach (var item in _validItems)
            {
                if (!initialPackIds.Contains(item.Id))
                    continue;

                item.SetUp(_iapService.GetBundle(item.Id), RefreshItems);
                item.gameObject.SetActive(true);
                _showedItems.Add(item);
            }

            UpdateSpacingGroups();
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);

            bgCanvasGroup.alpha = 0f;
            _contentCanvasGroup.alpha = 0f;
            moreOfferButton.gameObject.SetActive(_showedItems.Count < _validItems.Count);

            // Đặt offset và chạy sweep trước khi fade để tránh nháy 1 frame ở vị trí cuối.
            PlaySweepAnimation(_showedItems);

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(1f, 0.15f));
            seq.Join(_contentCanvasGroup.DOFade(1f, 0.15f));
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            _contentCanvasGroup.DOKill();

            Sequence seq = DOTween.Sequence();
            seq.Join(bgCanvasGroup.DOFade(0f, 0.15f));
            seq.Join(_contentCanvasGroup.DOFade(0f, 0.15f));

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

        private void OnMoreOfferClicked()
        {
            if (_isFullShown)
                return;

            _isFullShown = true;
            scrollRect.enabled = true;
            moreOfferButton.gameObject.SetActive(false);

            foreach (var item in _validItems)
            {
                if (item.gameObject.activeSelf)
                    continue;

                item.SetUp(_iapService.GetBundle(item.Id), RefreshItems);
                item.gameObject.SetActive(true);
                _showedItems.Add(item);
            }

            UpdateSpacingGroups();
            PlaySweepAnimation(_showedItems);
        }

        private void RefreshItems()
        {
            foreach (var item in _showedItems)
            {
                item.Refresh();
            }

            _showedItems.RemoveAll(i => !i.gameObject.activeSelf);
            _validItems.RemoveAll(i => !i.ValidateShow());

            UpdateSpacingGroups();
            PlaySweepAnimation(_showedItems);
        }

        private void PlaySweepAnimation(List<ShopItem> items)
        {
            ScrollToTop();

            // Stagger theo đúng thứ tự sắp xếp trong prefab (hierarchy), không theo thứ tự add vào list.
            var ordered = items.OrderBy(i => _allItems.IndexOf(i)).ToList();
            for (int i = 0; i < ordered.Count; i++)
            {
                var iDelay = i * delay;
                ordered[i].OnSweepAnimation(xOffset, iDelay, sweepDuration, curve, true);
            }
        }

        private void ScrollToTop()
        {
            // Ép rebuild layout ngay để content height cập nhật trước khi set scroll,
            // nếu không verticalNormalizedPosition sẽ bị layout đè lại về cuối trang.
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private void UpdateSpacingGroups()
        {
            foreach (var spacingGroup in spacingGroups)
            {
                spacingGroup.spacingObject.SetActive(spacingGroup.conditionObjects.Any(x => x.activeSelf));
            }
        }
    }
}