using DG.Tweening;
using MNV;
using System;
using UnityEngine;

namespace MNV
{
    public class UIEffectService : MonoBehaviour, IUIEffectService
    {
        [Header("HUD Targets")]
        [SerializeField] private RectTransform coinTarget;
        [SerializeField] private RectTransform punchCoinTarget;
        [SerializeField] private RectTransform boosterTarget;

        [SerializeField] private CurrencyFlyController flyController;

        private Tween coinPunchTween, boosterPunchTween;

        private void Awake()
        {
            GameServices.UIEffect = this;
        }

        public void FlyCoin(
            RectTransform from,
            int count = 10,
            Action onComplete = null)
        {
            flyController.Fly(
                CurrencyType.Coin,
                from,
                coinTarget,
                count,
                () =>
                {
                    AddImpactCoin();
                },
                onComplete);
        }

        public void FlyBooster(
            RectTransform from,
            int count = 3,
            Action onComplete = null)
        {
            flyController.Fly(
                CurrencyType.Booster,
                from,
                boosterTarget,
                count,
                () =>
                {
                    AddImpactBooster(boosterTarget);
                },
                onComplete);
        }

        private void AddImpactCoin()
        {
            UserData.AddCoin(1, isEventCallLater: true, isSaveDataNow: false);
            if (punchCoinTarget == null) return;

            if (coinPunchTween != null && coinPunchTween.IsActive() && coinPunchTween.IsPlaying())
                return;

            UserData.UpdateCoinUI();
            punchCoinTarget.localScale = Vector3.one;
            coinPunchTween = punchCoinTarget.DOPunchScale(
                Vector3.one * 0.13f,
                0.11f,
                5,
                0.5f);
        }

        private void AddImpactBooster(RectTransform target)
        {
            if (target == null) return;

            if (boosterPunchTween != null && boosterPunchTween.IsActive() && boosterPunchTween.IsPlaying())
                return;

            target.localScale = Vector3.one;
            boosterPunchTween = target.DOPunchScale(
                Vector3.one * 0.13f,
                0.08f,
                5,
                0.5f);
        }
    }
}