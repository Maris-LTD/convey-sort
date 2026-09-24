using System;
using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;
using PurchaseWhere = Games.Core.Economy.PurchaseWhere;

namespace Games.Modules.Shop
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
            _items ??= GetComponentsInChildren<ShopItem>(true).ToList();
            foreach (var item in _items)
            {
                item.SetUp(item.Id, RefreshItems);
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
            _items ??= GetComponentsInChildren<ShopItem>(true).ToList();
            PlaySweepAnimation();
        }

        private void PlaySweepAnimation()
        {
            int shown = 0;
            foreach (var item in _items)
            {
                if (!item.gameObject.activeSelf)
                    continue;

                item.OnSweepAnimation(xOffset, shown * delay, sweepDuration, curve);
                shown++;
            }
        }

        private void RefreshItems()
        {
            foreach (var item in _items)
            {
                item.Refresh();
            }
            scrollRect.verticalNormalizedPosition = 1;
            PlaySweepAnimation();

            foreach (var spacingGroup in spacingGroups)
            {
                spacingGroup.spacingObject.SetActive(spacingGroup.conditionObjects.Any(x => x.activeSelf));
            }
        }
    }
}