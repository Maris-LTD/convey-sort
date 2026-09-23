using System;
using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using Games.Core.Ui;
using MNV;
using UnityEngine;
using UnityEngine.UI;
using PurchaseWhere = Games.Core.Economy.PurchaseWhere;

namespace BallSort.OutGame
{
    [Serializable]
    public class SpacingGroup
    {
        public GameObject spacingObject;
        public List<GameObject> conditionObjects;
    }
    
    public class ShopPage : SlidePage
    {
        [SerializeField] private float xOffset;
        [SerializeField] private float delay;
        [SerializeField] private float sweepDuration;
        [SerializeField] private AnimationCurve curve;
        [SerializeField] private ScrollRect scrollRect;
        
        [Header("Spacing")]
        [SerializeField] private List<SpacingGroup> spacingGroups;
        
        private List<ShopItem> _items;
        private bool _isInitialize;
        
        [Inject] private readonly IIapService _iapService;

        // Gán cho cả item đang tắt: OnEnable/RefreshItems chỉ quét item đang bật, item mở khoá sau
        // sẽ không đi qua đó nữa.
        protected override void Awake()
        {
            base.Awake();
            foreach (var item in GetComponentsInChildren<ShopItem>(true))
            {
                item.SetOfferWhere(PurchaseWhere.Shop);
            }
        }

        private void OnEnable()
        {
            _items ??=  GetComponentsInChildren<ShopItem>().ToList();
            foreach (var item in _items)
            {
                item.SetUp(_iapService.GetBundle(item.Id), RefreshItems);
            }
            
            foreach (var spacingGroup in spacingGroups)
            {
                spacingGroup.spacingObject.SetActive(spacingGroup.conditionObjects.Any(x => x.activeSelf));
            }
        }

        public override void Show(bool fromRight)
        {
            if (_isInitialize)
            {
                scrollRect.verticalNormalizedPosition = 1;
            }
            
            _isInitialize = true;
            base.Show(fromRight);
            _items ??= GetComponentsInChildren<ShopItem>().ToList();
            for (int i = 0; i < _items.Count; i++)
            {
                var iDelay = i * delay;
                _items[i].OnSweepAnimation(xOffset, iDelay, sweepDuration, curve);
            }
        }

        private void RefreshItems()
        {
            foreach (var item in _items)
            {
                item.Refresh();
            }
            scrollRect.verticalNormalizedPosition = 1;
            _items = GetComponentsInChildren<ShopItem>(false).ToList();
            for (int i = 0; i < _items.Count; i++)
            {
                var iDelay = i * delay;
                _items[i].OnSweepAnimation(xOffset, iDelay, sweepDuration, curve);
            }

            foreach (var spacingGroup in spacingGroups)
            {
                spacingGroup.spacingObject.SetActive(spacingGroup.conditionObjects.Any(x => x.activeSelf));
            }
        }
    }
}