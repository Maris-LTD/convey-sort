using System;
using System.Collections.Generic;
using System.Reflection;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.GameFlow.Tests
{
    public class AdsFlowTimingTests
    {
        private sealed class FakeGameAds : IGameAds
        {
            public readonly List<string> ShownInterPlacements = new();
            public readonly List<string> ShownRewardPlacements = new();
            public Action LastInterOnComplete;
            public Action LastInterOnFail;

            public bool CanShowReward(string placement) => true;
            public void NotifyRewardOffered(string placement) { }

            public bool TryShowReward(string placement, Action onComplete, Action onFail)
            {
                ShownRewardPlacements.Add(placement);
                onComplete?.Invoke();
                return true;
            }

            public bool TryShowInter(string placement, Action onComplete, Action onFail)
            {
                ShownInterPlacements.Add(placement);
                LastInterOnComplete = onComplete;
                LastInterOnFail = onFail;
                return true;
            }
        }

        [Test]
        public void NoMovesPopup_DoesNotInjectOrCallInterstitialAds()
        {
            FieldInfo adsField = typeof(NoMovesPopup).GetField("_gameAdsService", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNull(adsField, "NoMovesPopup should no longer have _gameAdsService injected");
        }

        [Test]
        public void InGameSettingsPopup_DoesNotInjectOrCallResumeLevelInterstitial()
        {
            FieldInfo adsField = typeof(InGameSettingsPopup).GetField("_gameAdsService", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNull(adsField, "InGameSettingsPopup should no longer have _gameAdsService injected");

            FieldInfo skipField = typeof(InGameSettingsPopup).GetField("_skipResumeAds", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNull(skipField, "InGameSettingsPopup should no longer retain _skipResumeAds field");
        }

        [Test]
        public void LosePopup_OpenQuitPopup_TriggersLoseLevelInterstitial()
        {
            var go = new GameObject("TestLosePopup");
            var losePopup = go.AddComponent<LosePopup>();
            var fakeAds = new FakeGameAds();

            FieldInfo adsField = typeof(LosePopup).GetField("_gameAdsService", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(adsField, "LosePopup must inject _gameAdsService");
            adsField.SetValue(losePopup, fakeAds);

            MethodInfo openQuitMethod = typeof(LosePopup).GetMethod("OpenQuitPopup", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(openQuitMethod, "LosePopup must have OpenQuitPopup method");

            openQuitMethod.Invoke(losePopup, null);

            Assert.AreEqual(1, fakeAds.ShownInterPlacements.Count);
            Assert.AreEqual(GameFlowAds.LoseLevel, fakeAds.ShownInterPlacements[0]);
            Assert.IsNotNull(fakeAds.LastInterOnComplete, "Continuation onComplete callback should be provided");
            Assert.IsNotNull(fakeAds.LastInterOnFail, "Continuation onFail callback should be provided");
            Assert.AreEqual(fakeAds.LastInterOnComplete, fakeAds.LastInterOnFail, "Both callbacks should proceed to quit safely");
            Assert.AreEqual(0, fakeAds.ShownRewardPlacements.Count);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void LosePopup_OnAdsContinueButtonClicked_TriggersPlayOnContinueRewardOnly()
        {
            var go = new GameObject("TestLosePopup");
            var losePopup = go.AddComponent<LosePopup>();
            var fakeAds = new FakeGameAds();

            FieldInfo adsField = typeof(LosePopup).GetField("_gameAdsService", BindingFlags.Instance | BindingFlags.NonPublic);
            adsField.SetValue(losePopup, fakeAds);

            MethodInfo adsContinueMethod = typeof(LosePopup).GetMethod("OnAdsContinueButtonClicked", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(adsContinueMethod, "LosePopup must have OnAdsContinueButtonClicked method");

            adsContinueMethod.Invoke(losePopup, null);

            Assert.AreEqual(1, fakeAds.ShownRewardPlacements.Count);
            Assert.AreEqual(GameFlowAds.PlayOnContinue, fakeAds.ShownRewardPlacements[0]);
            Assert.AreEqual(0, fakeAds.ShownInterPlacements.Count, "No interstitial ad should be triggered on revive attempt");

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
