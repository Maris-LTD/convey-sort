using System;
using UnityEngine;

public interface IUIEffectService
{
    void FlyCoin(
        RectTransform from,
        int count = 10,
        Action onComplete = null);

    void FlyBooster(
        RectTransform from,
        int count = 3,
        Action onComplete = null);
}

public enum CurrencyType
{
    Coin,
    Booster
}