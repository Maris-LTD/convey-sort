using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class BottomTabVisual : MonoBehaviour
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private RectTransform fakeImg;
        [SerializeField] private BottomTabContent content;
        [SerializeField] private List<LayoutElement> layout;

        private const float Ratio = 1.14236111111111f;
        private Vector2 sizeDelta = new Vector2(0, 0);
        private static bool _isSetFirstTime;
        
        private void Awake()
        {
            StartCoroutine(SetSizeCoroutine(0.2f));
        }

        public void SetSelected(bool selected, float tweenTime = 0.2f)
        {
            layout.ForEach(l => l.preferredWidth = !selected ? 0 : 120);
            
            if (selected)
            {
                fakeImg.DOKill();
                // fakeImg.sizeDelta = new Vector2(rect.rect.width * Ratio, fakeImg.sizeDelta.y);
                fakeImg.SetParent(rect, true);
                fakeImg.SetSiblingIndex(1);
                fakeImg.DOLocalMove(new Vector3(0, fakeImg.transform.localPosition.y, 0), tweenTime).SetEase(Ease.OutCubic);
                fakeImg.DOSizeDelta(new Vector2( 42 , fakeImg.sizeDelta.y), tweenTime).SetEase(Ease.OutCubic);
                _isSetFirstTime = true;
            }
            
            content.SetSelected(selected, tweenTime);
        }
        
        private IEnumerator SetSizeCoroutine(float tweenTime = 0.2f)
        {
            yield return new WaitForSeconds(tweenTime);
            sizeDelta = fakeImg.sizeDelta;
        }
    }
}
