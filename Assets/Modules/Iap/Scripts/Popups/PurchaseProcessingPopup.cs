using DG.Tweening;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Iap
{
    [PopupPath("Iap/Popups/PurchaseProcessingPopup")]
    public class PurchaseProcessingPopup : PopupBase
    {
        [SerializeField] private RectTransform spinner;
        [SerializeField] private float spinDuration = 1f;

        private Tween _spinTween;

        public override void Show()
        {
            base.Show();
            if (spinner != null)
            {
                _spinTween?.Kill();
                _spinTween = spinner.DOLocalRotate(new Vector3(0, 0, -360), spinDuration, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear)
                    .SetLoops(-1, LoopType.Restart);
            }
        }

        public override void Hide()
        {
            _spinTween?.Kill();
            _spinTween = null;
            base.Hide();
        }
    }
}
