using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [PopupPath("BattlePass/BattlePassEventPopup")]
    public class BattlePassEventPopup : PopupBase
    {
        [Header("Header")]
        [SerializeField] private Button _infoButton;
        [SerializeField] private Slider _keysSlider;
        [SerializeField] private TextMeshProUGUI _keysText;
        [SerializeField] private TextMeshProUGUI _stageText;
        [SerializeField] private Button _premiumButton;
        [SerializeField] private TextMeshProUGUI _premiumText;
        [SerializeField] private GameObject _premiumTick;

        [Header("Stages")]
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _stageContainer;
        [SerializeField] private BattlePassStageItem _stagePrefab;
        [SerializeField] private float _itemHeight = 350f;
        [SerializeField] private BattlePassBonusBankView _bonusBank;
        [SerializeField] private RectTransform _header;
        [SerializeField] private Button _headerPremiumButton;

        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly BattlePassNavigator _navigator;
        [Inject] private readonly IGamePopup _popup;
        [Inject] private readonly IRewardPresenter _rewardPresenter;

        private readonly List<BattlePassStageItem> _items = new();
        private string _premiumDefaultText;

        public override void Init()
        {
            _infoButton.onClick.AddListener(() => _navigator.ShowInfo(null));
            _premiumButton.onClick.AddListener(PurchasePremium);
            if (_headerPremiumButton != null)
                _headerPremiumButton.onClick.AddListener(PurchasePremium);
            if (_premiumText != null)
                _premiumDefaultText = _premiumText.text;
        }

        private void OnEnable()
        {
            if (_service != null)
                _service.Changed += OnServiceChanged;
        }

        private void OnDisable()
        {
            if (_service != null)
                _service.Changed -= OnServiceChanged;
        }

        public override void Refresh()
        {
            if (_service == null)
                return;

            BattlePassSnapshot snapshot = _service.Snapshot;
            BuildItems(snapshot.StageCount);
            RefreshHeader(snapshot);
            if (_bonusBank != null)
                _bonusBank.Refresh(snapshot, _service.CanPurchasePremium, PurchasePremium);
            foreach (BattlePassStageItem item in _items)
                item.Refresh(_service, snapshot);
            ScrollTo(snapshot.CurrentStage, snapshot.StageCount);
        }

        private void OnServiceChanged()
        {
            if (IsShowing)
                Refresh();
        }

        private void BuildItems(int stageCount)
        {
            while (_items.Count < stageCount)
                _items.Add(Instantiate(_stagePrefab, _stageContainer));

            for (int i = 0; i < _items.Count; i++)
            {
                bool used = i < stageCount;
                _items[i].gameObject.SetActive(used);
                if (!used)
                    continue;

                ((RectTransform)_items[i].transform).anchoredPosition =
                    new Vector2(0f, BankHeight + SlotOf(i, stageCount) * _itemHeight);
                _items[i].Bind(_service, i, Claim);
            }

            _stageContainer.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                BankHeight + _itemHeight * stageCount + HeaderHeight);
        }

        private void RefreshHeader(BattlePassSnapshot snapshot)
        {
            float fill = snapshot.IsCompleted || snapshot.KeysNeeded <= 0
                ? 1f
                : (float)snapshot.KeysInStage / snapshot.KeysNeeded;
            _keysSlider.minValue = 0f;
            _keysSlider.maxValue = 1f;
            _keysSlider.value = Mathf.Clamp01(fill);

            if (_keysText != null)
                _keysText.text = snapshot.IsCompleted
                    ? BattlePassFormat.CompletedText
                    : $"{snapshot.KeysInStage}/{snapshot.KeysNeeded}";
            if (_stageText != null)
                _stageText.text = Mathf.Min(snapshot.CurrentStage + 1, snapshot.StageCount).ToString();

            bool premium = snapshot.IsPremium;
            bool canPurchase = _service.CanPurchasePremium;
            _premiumButton.interactable = canPurchase;
            if (_headerPremiumButton != null)
                _headerPremiumButton.interactable = canPurchase;
            if (_premiumTick != null)
                _premiumTick.SetActive(premium);
            if (_premiumText != null)
                _premiumText.text = _service.TryGetPremiumPrice(out string price) ? price : _premiumDefaultText;
        }

        private void ScrollTo(int stage, int stageCount)
        {
            if (_scrollRect == null || _scrollRect.viewport == null)
                return;

            float scrollable = _stageContainer.rect.height - _scrollRect.viewport.rect.height;
            if (scrollable <= 0f)
                return;

            float centerY = BankHeight + (SlotOf(stage, stageCount) + 0.5f) * _itemHeight -
                            _scrollRect.viewport.rect.height * 0.5f;
            _scrollRect.StopMovement();
            _scrollRect.verticalNormalizedPosition = Mathf.Clamp01(centerY / scrollable);
        }

        private float BankHeight => _bonusBank != null && _bonusBank.gameObject.activeSelf ? _bonusBank.Height : 0f;

        private float HeaderHeight => _header != null && _header.gameObject.activeSelf ? _header.rect.height : 0f;

        private static int SlotOf(int stage, int stageCount)
        {
            return stageCount - 1 - stage;
        }

        private void Claim(int stage, BattlePassTrack track)
        {
            IReadOnlyList<RewardData> rewards = _service.GetRewards(stage, track);
            if (!_service.Claim(stage, track, addToCache: true))
                return;

            var shown = new RewardData[rewards.Count];
            for (int i = 0; i < rewards.Count; i++)
                shown[i] = rewards[i];

            _rewardPresenter?.ShowRewards(BattlePassPopup.RewardTitle, BattlePassPopup.RewardTitleSize, shown,
                () => _popup.Hide(this));
        }

        private void PurchasePremium()
        {
            _service.PurchasePremium(PurchaseWhere.Shop, Refresh);
        }
    }
}
