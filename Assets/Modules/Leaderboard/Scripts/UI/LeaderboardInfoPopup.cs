using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    [PopupPath("Leaderboard/Popups/LeaderboardInfoPopup")]
    public class LeaderboardInfoPopup : PopupBase
    {
        [SerializeField] private List<GameObject> scaleObjects;
        
        [Inject] private readonly IGameAudio _gameAudio;
        
        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            Refresh();

            scaleObjects.ForEach(obj => obj.transform.localScale = Vector3.zero);

            Sequence seq = DOTween.Sequence();

            seq.Join(bgCanvasGroup.DOFade(1f, 0.15f));

            int count = 0;
            
            for (int i = 0; i < scaleObjects.Count; i++)
            {
                var delay = i * 0.1f + 0.15f;
                seq.Insert(delay, scaleObjects[i].transform.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutBack));
                if (count ++ % 2 ==0)
                {
                    seq.InsertCallback(delay, () =>
                    {
                        _gameAudio.PlaySfx(LeaderboardSfx.ToolTipOpen);
                    });
                }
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

            seq.Join(
                bgCanvasGroup.DOFade(0f, 0.15f)
            );

            if (content.TryGetComponent<CanvasGroup>(out CanvasGroup canvasGroup))
            {
                seq.Join(
                    canvasGroup.DOFade(0f, 0.15f)
                );
            }

            seq.OnComplete(() =>
            {
                gameObject.SetActive(false);
                canvasGroup.alpha = 1f;
                if (_invokeCallbackOnHide)
                {
                    _onHideComplete?.Invoke();
                    _invokeCallbackOnHide = false;
                }
                _onHideComplete = null;
            });
        }
    }
}