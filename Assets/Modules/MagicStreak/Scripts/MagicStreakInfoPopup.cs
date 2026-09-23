using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    [PopupPath("MagicStreak/Popups/MagicStreakInfoPopup")]
    public class MagicStreakInfoPopup : PopupBase
    {
        [SerializeField] private List<GameObject> scaleObjects;

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            Refresh();

            // Bỏ qua phần tử null/đã bị destroy (obj != null của Unity bắt cả 2) để tránh
            // NullReferenceException khi Show() — animation vẫn chạy cho các object còn sống.
            scaleObjects.ForEach(obj =>
            {
                if (obj != null)
                    obj.transform.localScale = Vector3.zero;
            });

            Sequence seq = DOTween.Sequence();

            seq.Join(bgCanvasGroup.DOFade(1f, 0.15f));

            for (int i = 0; i < scaleObjects.Count; i++)
            {
                if (scaleObjects[i] == null)
                    continue;

                var delay = i * 0.1f + 0.15f;
                seq.Insert(delay, scaleObjects[i].transform.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutBack));
            }
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            content.DOKill();

            Sequence seq = DOTween.Sequence();

            seq.Join(bgCanvasGroup.DOFade(0f, 0.15f));

            if (content.TryGetComponent<CanvasGroup>(out CanvasGroup canvasGroup))
            {
                seq.Join(canvasGroup.DOFade(0f, 0.15f));
            }

            seq.OnComplete(() =>
            {
                gameObject.SetActive(false);
                if (canvasGroup != null)
                    canvasGroup.alpha = 1f;

                if (_invokeCallbackOnHide)
                {
                    _onHideComplete?.Invoke();
                    _invokeCallbackOnHide = false;
                }
                _onHideComplete = null;
            });
        }

        public override void SetOnHideComplete(Action callback)
        {
            _invokeCallbackOnHide = true;
            base.SetOnHideComplete(callback);
        }
    }
}