using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    [PopupPath("BattlePass/BattlePassInfoPopup")]
    public class BattlePassInfoPopup : PopupBase
    {
        private const float FadeDuration = 0.15f;
        private const float ScaleDuration = 0.15f;
        private const float ScaleStagger = 0.1f;

        [SerializeField] private List<GameObject> scaleObjects = new List<GameObject>();

        private Sequence _sequence;

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);

            KillSequence();
            content.localScale = Vector3.one;
            SetContentAlpha(1f);
            Refresh();

            for (int i = 0; i < scaleObjects.Count; i++)
            {
                if (scaleObjects[i] != null)
                    scaleObjects[i].transform.localScale = Vector3.zero;
            }

            _sequence = DOTween.Sequence();
            _sequence.Join(bgCanvasGroup.DOFade(1f, FadeDuration));

            for (int i = 0; i < scaleObjects.Count; i++)
            {
                if (scaleObjects[i] == null)
                    continue;

                var delay = i * ScaleStagger + FadeDuration;
                _sequence.Insert(delay, scaleObjects[i].transform.DOScale(Vector3.one, ScaleDuration).SetEase(Ease.OutBack));
            }
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            KillSequence();
            bgCanvasGroup.DOKill();

            _sequence = DOTween.Sequence();
            _sequence.Join(bgCanvasGroup.DOFade(0f, FadeDuration));

            if (content.TryGetComponent(out CanvasGroup contentGroup))
                _sequence.Join(contentGroup.DOFade(0f, FadeDuration));

            _sequence.OnComplete(OnHidden);
        }

        public override void SetOnHideComplete(Action callback)
        {
            _invokeCallbackOnHide = true;
            base.SetOnHideComplete(callback);
        }

        private void OnHidden()
        {
            _sequence = null;
            gameObject.SetActive(false);
            SetContentAlpha(1f);

            var callback = _invokeCallbackOnHide ? _onHideComplete : null;
            _invokeCallbackOnHide = false;
            _onHideComplete = null;
            callback?.Invoke();
        }

        private void SetContentAlpha(float alpha)
        {
            if (content.TryGetComponent(out CanvasGroup contentGroup))
                contentGroup.alpha = alpha;
        }

        private void KillSequence()
        {
            if (_sequence == null)
                return;

            _sequence.Kill();
            _sequence = null;
        }

        private void OnDisable()
        {
            KillSequence();
        }
    }
}
