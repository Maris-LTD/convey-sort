using System;
using UnityEngine;

namespace MNV
{
    public interface IUIEffectService
    {
        /// <summary>
        /// hàm này tự cộng coin vào Userdata rồi. Chỉ cần gọi callback userdata.save() ở onComplete
        /// </summary>
        /// <param name="from"></param>
        /// <param name="count"></param>
        /// <param name="onComplete"></param>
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
}