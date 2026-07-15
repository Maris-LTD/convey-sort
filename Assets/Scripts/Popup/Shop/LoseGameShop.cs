using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    public class LoseGameShop : MonoBehaviour
    {
        private const int MaxPacks = 3;

        [SerializeReference] private IMiniShopPackProvider shopPackProvider;

        [SerializeField] private HorizontalPager pager;
        [SerializeField] private ShopPageIndicator indicator;

        [Inject] private readonly IIapService _iapService;
        [Inject] private readonly IReviveOfferService _reviveOffer;

        public event Action OnRevivePurchased;

        private List<ShopItem> _allItems;
        private readonly List<ShopItem> _shownItems = new();

        private void Awake()
        {
            _allItems = GetComponentsInChildren<ShopItem>(true).ToList();
            indicator.OnKnobClicked += OnKnobClicked;
            pager.OnPageChanged += OnPageChanged;
        }

        private void OnDestroy()
        {
            indicator.OnKnobClicked -= OnKnobClicked;
            pager.OnPageChanged -= OnPageChanged;
            if (_reviveOffer != null)
                _reviveOffer.OnChanged -= OnOfferChanged;
        }

        // Gọi 1 lần mỗi khi LosePopup hiện (1 loss = 1 lần): đếm thua + kích hoạt offer trước khi chọn pack.
        public void OnShown()
        {
            if (_reviveOffer != null)
            {
                _reviveOffer.OnChanged -= OnOfferChanged;
                _reviveOffer.OnChanged += OnOfferChanged;
                _reviveOffer.OnLosePresented(UserData.Level);
            }

            Setup();
        }

        public void Setup()
        {
            _allItems ??= GetComponentsInChildren<ShopItem>(true).ToList();

            _shownItems.Clear();
            _allItems.ForEach(x => x.gameObject.SetActive(false));

            foreach (var item in _allItems)
            {
                item.SetUp(_iapService.GetBundle(item.Id), () => OnPackPurchased(item));
            }
            
            var packIds = shopPackProvider.GetInitialPackIds(_allItems).Take(MaxPacks);

            foreach (var id in packIds)
            {
                var item = _allItems.FirstOrDefault(i => i.Id == id);
                if (item == null)
                    continue;

                item.transform.SetSiblingIndex(_shownItems.Count);
                item.gameObject.SetActive(true);
                _shownItems.Add(item);
            }

            pager.Setup(_shownItems.Select(i => (RectTransform)i.transform).ToList());
            indicator.Setup(_shownItems.Count);
            indicator.SetSelected(0);
        }

        private void OnPackPurchased(ShopItem item)
        {
            if (item.Category == PackCategory.Revive)
            {
                _reviveOffer?.ConsumeOnPurchase();
                OnRevivePurchased?.Invoke();
                return;
            }

            Setup();
        }

        private void OnOfferChanged() => Setup();

        private void OnKnobClicked(int index) => pager.GoToPage(index);

        private void OnPageChanged(int index) => indicator.SetSelected(index);
    }
}
