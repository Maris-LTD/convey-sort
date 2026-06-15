using System;
using UnityEngine;

public class UIEffectService : MonoBehaviour, IUIEffectService
{
    [Header("HUD Targets")]
    [SerializeField] private RectTransform coinTarget;
    [SerializeField] private RectTransform boosterTarget;

    [SerializeField] private CurrencyFlyController flyController;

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
            onComplete);
    }
}