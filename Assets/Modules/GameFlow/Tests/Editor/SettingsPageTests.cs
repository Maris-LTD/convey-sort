using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.GameFlow.Tests
{
    public class SettingsPageTests
    {
        private class MockFeedbackSettings : IFeedbackSettings
        {
            public bool IsMusicEnabled { get; set; } = true;
            public bool IsSfxEnabled { get; set; } = true;
            public bool IsHapticEnabled { get; set; } = true;

            public void SetMusicEnabled(bool enabled) => IsMusicEnabled = enabled;
            public void SetSfxEnabled(bool enabled) => IsSfxEnabled = enabled;
            public void SetHapticEnabled(bool enabled) => IsHapticEnabled = enabled;
        }

        [Test]
        public void SettingsPage_InheritsFromSlidePage()
        {
            var go = new GameObject("TestSettingsPage");
            var page = go.AddComponent<SettingsPage>();

            Assert.IsNotNull(page);
            Assert.IsInstanceOf<SlidePage>(page);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SettingsPage_OnMusicChanged_UpdatesFeedbackSettings()
        {
            var go = new GameObject("TestSettingsPage");
            var page = go.AddComponent<SettingsPage>();
            var mock = new MockFeedbackSettings();
            page.SetFeedbackSettings(mock);

            page.OnMusicChanged(false);
            Assert.IsFalse(mock.IsMusicEnabled);

            page.OnMusicChanged(true);
            Assert.IsTrue(mock.IsMusicEnabled);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SettingsPage_OnSfxChanged_UpdatesFeedbackSettings()
        {
            var go = new GameObject("TestSettingsPage");
            var page = go.AddComponent<SettingsPage>();
            var mock = new MockFeedbackSettings();
            page.SetFeedbackSettings(mock);

            page.OnSfxChanged(false);
            Assert.IsFalse(mock.IsSfxEnabled);

            page.OnSfxChanged(true);
            Assert.IsTrue(mock.IsSfxEnabled);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SettingsPage_OnVibrationChanged_UpdatesFeedbackSettings()
        {
            var go = new GameObject("TestSettingsPage");
            var page = go.AddComponent<SettingsPage>();
            var mock = new MockFeedbackSettings();
            page.SetFeedbackSettings(mock);

            page.OnVibrationChanged(false);
            Assert.IsFalse(mock.IsHapticEnabled);

            page.OnVibrationChanged(true);
            Assert.IsTrue(mock.IsHapticEnabled);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SettingsPage_SetScreenMode_SwitchesActiveModeAndRoots()
        {
            var go = new GameObject("TestSettingsPage");
            var page = go.AddComponent<SettingsPage>();

            page.SetScreenMode(SettingsScreenMode.SettingsOnly);
            Assert.AreEqual(SettingsScreenMode.SettingsOnly, page.ScreenMode);
            Assert.AreEqual(SettingsScreenMode.SettingsOnly, SettingsPage.ActiveScreenMode);

            page.SetScreenMode(SettingsScreenMode.ProfileAndSettings);
            Assert.AreEqual(SettingsScreenMode.ProfileAndSettings, page.ScreenMode);
            Assert.AreEqual(SettingsScreenMode.ProfileAndSettings, SettingsPage.ActiveScreenMode);

            Object.DestroyImmediate(go);
        }
    }
}

