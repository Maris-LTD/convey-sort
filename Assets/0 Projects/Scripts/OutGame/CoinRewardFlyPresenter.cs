using System;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using MNV.RewardFly;
using UnityEngine;

namespace BallSort.OutGame
{
    public class CoinRewardFlyPresenter : MonoBehaviour
    {
        [SerializeField] private RectTransform source;

        [Inject] private readonly IGameCoinData _gameCoinData;

        public bool CanPlayAnim()
        {
            int pending = _gameCoinData.CachedCoin;
            if (pending <= 0 || GameServices.RewardFly == null)
            {
                return false;
            }

            return true;
        }
        
        public void Play(Action onComplete = null)
        {
            int pending = _gameCoinData.CachedCoin;
            if (pending <= 0 || GameServices.RewardFly == null)
            {
                _gameCoinData.ReleaseCache(pending);
                onComplete?.Invoke();
                return;
            }

            GameServices.RewardFly.Fly(new RewardFlyRequest
            {
                RewardId = RewardIds.Coin,
                TargetId = RewardTargetId.CoinBar,
                From = source,
                Amount = pending,
                OnItemArrived = share => _gameCoinData.ReleaseCache(share),
                OnComplete = () =>
                {
                    _gameCoinData.ReleaseCache(_gameCoinData.CachedCoin);
                    onComplete?.Invoke();
                }
            });
        }
    }
}
