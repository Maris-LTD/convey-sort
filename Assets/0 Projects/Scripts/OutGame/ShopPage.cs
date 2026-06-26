using System.Collections.Generic;
using System.Linq;
using Electron.Eject;
using MNV;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    public class ShopPage : SlidePage
    {
        [SerializeField] private float xOffset;
        [SerializeField] private float delay;
        [SerializeField] private float sweepDuration;
        [SerializeField] private AnimationCurve curve;
        [SerializeField] private ScrollRect scrollRect;
        
        private List<ShopItem> _items;
        private bool _isInitialize;
        
        [Inject] private readonly IShopData _shopData;
        
        private void OnEnable()
        {
            var   bundleDatas = _shopData.GetBundleDetails();
            _items ??=  GetComponentsInChildren<ShopItem>().ToList();
            foreach (var item in _items)
            {
                item.SetUp(bundleDatas.Find(x => x.productId == item.Id));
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
        
    }
}