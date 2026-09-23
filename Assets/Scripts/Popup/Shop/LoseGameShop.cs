using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.OutGame;
using Electron.Eject;
using Games.Modules.GameFlow;
using UnityEngine;
using PurchaseWhere = Games.Core.Economy.PurchaseWhere;

namespace MNV
{
    public class LoseGameShop : MonoBehaviour, ILoseOfferContent
    {
        private const int MaxPacks = 3;

        [SerializeReference] private IMiniShopPackProvider shopPackProvider;

        [SerializeField] private HorizontalPager pager;
        [SerializeField] private ShopPageIndicator indicator;

        [Inject] private readonly IIapService _iapService;
        [Inject] private readonly IReviveOfferService _reviveOffer;

        public event Action OnRevivePurchased;

        private List<ShopItem> _allItems;
        private readonly List<ShopItem> _validItems = new();
        private readonly List<ShopItem> _shownItems = new();

        private void Awake()
        {
            _allItems = CollectItems();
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
            _allItems ??= CollectItems();

            _shownItems.Clear();

            foreach (var item in _allItems)
            {
                item.SetUp(_iapService.GetBundle(item.Id), () => OnPackPurchased(item));
            }

            _validItems.Clear();
            _validItems.AddRange(_allItems.Where(i => i.ValidateShow()));

            var packIds = shopPackProvider.GetInitialPackIds(_validItems).Take(MaxPacks).ToList();

            // Chỉ tắt gói KHÔNG được chọn, và tắt SAU khi SetUp (Refresh() bên trong SetUp tự gọi
            // SetActive() bật item lên). Không được tắt/bật gói đang hiện: Setup() còn chạy lại sau
            // mỗi lần mua và mỗi lần offer đổi trạng thái — đụng vào sẽ reset cờ của ShopItem và
            // bắn thêm iap_offer_shown cho gói chưa hề rời màn hình.
            foreach (var item in _allItems)
            {
                if (!packIds.Contains(item.Id))
                    item.gameObject.SetActive(false);
            }

            foreach (var id in packIds)
            {
                var item = _validItems.FirstOrDefault(i => i.Id == id);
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

        // LoseGameShop nằm trong LosePopup/QuitPopup -> mọi gói trong đây thuộc out_of_moves_popup.
        private List<ShopItem> CollectItems()
        {
            var items = GetComponentsInChildren<ShopItem>(true).ToList();
            items.ForEach(item => item.SetOfferWhere(PurchaseWhere.OutOfMovesPopup));
            return items;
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
