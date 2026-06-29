using System;
using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using MNV;
using UnityEngine;
using UnityEngine.UI;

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