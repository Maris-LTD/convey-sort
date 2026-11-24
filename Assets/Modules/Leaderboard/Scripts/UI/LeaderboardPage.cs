using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using Games.Core.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard
{
    public class LeaderboardPage : SlidePage
    {
        [SerializeField] private LoopLeaderboard loop;
        [SerializeField] private Button infoButton;
        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject leaderboardContent;
        [SerializeField] private TMP_Text openRankText;

        [Header("Sub Tabs")]
        [SerializeField] private Button nationTabButton;
        [SerializeField] private Button globalTabButton;
        [SerializeField] private Image nationTabBg;
        [SerializeField] private Image globalTabBg;
        [SerializeField] private TMP_Text nationTabText;
        [SerializeField] private TMP_Text globalTabText;
        [SerializeField] private Color activeTabColor = new Color(0.24f, 0.65f, 0.95f, 1f);
        [SerializeField] private Color inactiveTabColor = new Color(0.2f, 0.25f, 0.35f, 0.8f);
        [SerializeField] private Color activeTextColor = Color.white;
        [SerializeField] private Color inactiveTextColor = new Color(0.75f, 0.75f, 0.8f, 1f);
        [SerializeField] private Sprite activeTabSprite;
        [SerializeField] private Sprite inactiveTabSprite;

        [Inject] private readonly ILeaderboardService leaderboard;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameUserData _userProfile;
        [Inject] private readonly IProfileEditor _profileEditor;
        [Inject] private readonly IModuleUiRegistry _moduleUi;

        private LeaderboardScope currentScope = LeaderboardScope.Nation;
        private System.Threading.CancellationTokenSource loopCts;

        public LeaderboardScope CurrentScope => currentScope;

        protected override void Awake()
        {
            base.Awake();
            _moduleUi?.RegisterPage(LeaderboardIds.Page, this);

            if (infoButton != null)
                infoButton.onClick.AddListener(ShowInfoPopup);

            if (nationTabButton != null)
                nationTabButton.onClick.AddListener(OnNationTabClicked);

            if (globalTabButton != null)
                globalTabButton.onClick.AddListener(OnGlobalTabClicked);
        }

        private void ShowInfoPopup()
        {
            _gamePopup?.Show<LeaderboardInfoPopup>();
        }

        private void OnNationTabClicked()
        {
            SwitchTabAsync(LeaderboardScope.Nation).Forget();
        }

        private void OnGlobalTabClicked()
        {
            SwitchTabAsync(LeaderboardScope.Global).Forget();
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);

            loopCts?.Cancel();
            loopCts = System.Threading.CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());

            var leaderboardUnlock = LeaderboardRemoteConfig.UnlockLevel;
            bool isUnlocked = _userProfile != null && _userProfile.Level >= leaderboardUnlock;

            if (openRankText != null)
                openRankText.text = $"Reach <color=yellow>Level {leaderboardUnlock}</color> to \njoin ranking";

            if (lockObject != null)
                lockObject.SetActive(!isUnlocked);

            if (leaderboardContent != null)
                leaderboardContent.SetActive(isUnlocked);

            if (isUnlocked)
            {
                SwitchTabAsync(currentScope, true).Forget();
            }
        }

        private void OnDisable()
        {
            loopCts?.Cancel();
        }

        private void OnDestroy()
        {
            _moduleUi?.UnregisterPage(LeaderboardIds.Page, this);
            loopCts?.Cancel();
            loopCts?.Dispose();

            if (infoButton != null)
                infoButton.onClick.RemoveAllListeners();

            if (nationTabButton != null)
                nationTabButton.onClick.RemoveAllListeners();

            if (globalTabButton != null)
                globalTabButton.onClick.RemoveAllListeners();
        }

        public async UniTask SwitchTabAsync(LeaderboardScope scope, bool forceReload = false)
        {
            if (currentScope == scope && !forceReload)
                return;

            currentScope = scope;
            UpdateTabVisuals();

            if (leaderboard == null)
                return;

            var ct = loopCts != null ? loopCts.Token : this.GetCancellationTokenOnDestroy();
            List<LeaderboardEntry> board = await leaderboard.LoadBoardAsync(scope).AttachExternalCancellation(ct);

            if (loop != null)
            {
                loop.SetData(board);
                loop.ScrollToTop();
            }

            EnsureValidUsername();
        }

        private void UpdateTabVisuals()
        {
            bool isNation = currentScope == LeaderboardScope.Nation;
            bool useSprites = activeTabSprite != null && inactiveTabSprite != null;

            if (nationTabBg != null)
            {
                if (useSprites)
                {
                    nationTabBg.sprite = isNation ? activeTabSprite : inactiveTabSprite;
                    nationTabBg.color = Color.white;
                }
                else
                {
                    nationTabBg.color = isNation ? activeTabColor : inactiveTabColor;
                }
            }

            if (globalTabBg != null)
            {
                if (useSprites)
                {
                    globalTabBg.sprite = !isNation ? activeTabSprite : inactiveTabSprite;
                    globalTabBg.color = Color.white;
                }
                else
                {
                    globalTabBg.color = !isNation ? activeTabColor : inactiveTabColor;
                }
            }

            if (nationTabText != null)
                nationTabText.color = useSprites ? Color.white : (isNation ? activeTextColor : inactiveTextColor);

            if (globalTabText != null)
                globalTabText.color = useSprites ? Color.white : (!isNation ? activeTextColor : inactiveTextColor);
        }

        private void EnsureValidUsername()
        {
            if (_userProfile == null || !UsernameValidator.IsDefaultName(_userProfile.UserName))
                return;

            _profileEditor?.Open();
        }
    }
}
