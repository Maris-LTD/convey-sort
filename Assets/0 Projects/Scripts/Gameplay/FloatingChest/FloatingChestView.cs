using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay.FloatingChest
{
    public class FloatingChestView : MonoBehaviour, IUiSlotContent
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject readyVisual;
        [SerializeField] private GameObject cooldownVisual;
        [SerializeField] private TMP_Text claimsBadgeText;
        [SerializeField] private TMP_Text cooldownTimerText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private FloatingChestAnimator animator;
        [SerializeField] private float cooldownAlpha = 0.5f;

        [Inject] private readonly IFloatingChestService _chestService;
        [Inject] private readonly IGameAds _gameAdsService;
        [Inject] private readonly IRewardGranter _rewardGranter;
        [Inject] private readonly IGameToast _gameToast;
        [Inject] private readonly IGamePopup _gamePopup;

        private IFloatingChestService _injectedChestService;
        private IGameAds _injectedAdsService;
        private IRewardGranter _injectedRewardGranter;
        private IGameToast _injectedToastService;
        private IGamePopup _injectedPopupService;
        private Coroutine _cooldownCoroutine;

        public GameObject ReadyVisual => readyVisual;
        public GameObject CooldownVisual => cooldownVisual;
        public TMP_Text ClaimsBadgeText => claimsBadgeText;
        public TMP_Text CooldownTimerText => cooldownTimerText;
        public CanvasGroup CanvasGroup => canvasGroup;
        public Button Button => button;

        private IFloatingChestService ChestService =>
            _injectedChestService ?? _chestService ?? EjectService<IFloatingChestService>.Value;

        private IGameAds AdsService =>
            _injectedAdsService ?? _gameAdsService ?? EjectService<IGameAds>.Value;

        private IGameToast ToastService =>
            _injectedToastService ?? _gameToast ?? EjectService<IGameToast>.Value;

        private IGamePopup PopupService =>
            _injectedPopupService ?? _gamePopup ?? EjectService<IGamePopup>.Value;

        private void Awake() => BindButton();
        private void OnEnable() => Refresh();
        private void OnDisable() => StopCooldownCoroutine();
        private void OnDestroy()
        {
            StopCooldownCoroutine();
            if (button != null) button.onClick.RemoveListener(OnChestClicked);
        }

        public void Configure(
            IFloatingChestService chestService,
            IGameAds adsService,
            IRewardGranter rewardGranter = null,
            IGameToast toastService = null,
            IGamePopup popupService = null)
        {
            _injectedChestService = chestService;
            _injectedAdsService = adsService;
            _injectedRewardGranter = rewardGranter;
            _injectedToastService = toastService;
            _injectedPopupService = popupService;
            BindButton();
            Refresh();
        }

        public void BindFields(
            Button targetButton,
            GameObject ready,
            GameObject cooldown,
            TMP_Text badgeText,
            TMP_Text timerText,
            CanvasGroup group = null,
            FloatingChestAnimator anim = null)
        {
            button = targetButton;
            readyVisual = ready;
            cooldownVisual = cooldown;
            claimsBadgeText = badgeText;
            cooldownTimerText = timerText;
            canvasGroup = group;
            animator = anim;
            BindButton();
        }

        public void Refresh()
        {
            var service = ChestService;
            if (service == null) return;

            if (service.RemainingClaimsToday <= 0)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);

            if (service.IsCooldownActive)
            {
                if (readyVisual != null) readyVisual.SetActive(false);
                if (cooldownVisual != null) cooldownVisual.SetActive(true);
                if (canvasGroup != null) canvasGroup.alpha = cooldownAlpha;

                UpdateCooldownTimerText(service.RemainingCooldownSeconds);
                StartCooldownCoroutine();
            }
            else
            {
                StopCooldownCoroutine();

                if (readyVisual != null) readyVisual.SetActive(true);
                if (cooldownVisual != null) cooldownVisual.SetActive(false);
                if (canvasGroup != null) canvasGroup.alpha = 1f;
                if (claimsBadgeText != null)
                    claimsBadgeText.text = $"{service.RemainingClaimsToday}/{service.MaxClaimsPerDay}";

                AdsService?.NotifyRewardOffered(AdPlacementIds.HomeFloatingChest);
            }
        }

        public void PlayEnter() => Refresh();

        public void UpdateCooldownTimerText(float seconds)
        {
            if (cooldownTimerText == null) return;
            int totalSec = Mathf.Max(0, Mathf.CeilToInt(seconds));
            cooldownTimerText.text = $"{totalSec / 60:D2}:{totalSec % 60:D2}";
        }

        public void OnChestClicked()
        {
            var service = ChestService;
            if (service == null) return;

            if (service.RemainingClaimsToday <= 0)
            {
                Refresh();
                return;
            }

            if (service.IsCooldownActive)
            {
                int totalSec = Mathf.Max(0, Mathf.CeilToInt(service.RemainingCooldownSeconds));
                ToastService?.Show($"Vui lòng đợi {totalSec / 60:D2}:{totalSec % 60:D2}");
                return;
            }

            var ads = AdsService;
            if (ads == null) return;

            if (!ads.CanShowReward(AdPlacementIds.HomeFloatingChest))
            {
                ToastService?.Show("Quảng cáo chưa sẵn sàng");
                return;
            }

            ads.TryShowReward(AdPlacementIds.HomeFloatingChest, HandleAdComplete, HandleAdFailed);
        }

        private void HandleAdComplete()
        {
            var service = ChestService;
            if (service == null) return;

            if (service.TryClaimChestReward(out var reward))
            {
                FloatingChestRewardPresenter.ShowReward(reward, PopupService);
                Refresh();
            }
        }

        private void HandleAdFailed() { }

        private void StartCooldownCoroutine()
        {
            if (_cooldownCoroutine != null || !gameObject.activeInHierarchy) return;
            _cooldownCoroutine = StartCoroutine(CooldownCountdownRoutine());
        }

        private void StopCooldownCoroutine()
        {
            if (_cooldownCoroutine != null)
            {
                StopCoroutine(_cooldownCoroutine);
                _cooldownCoroutine = null;
            }
        }

        private IEnumerator CooldownCountdownRoutine()
        {
            while (ChestService != null && ChestService.IsCooldownActive)
            {
                UpdateCooldownTimerText(ChestService.RemainingCooldownSeconds);
                yield return new WaitForSeconds(1f);
            }

            _cooldownCoroutine = null;
            Refresh();
        }

        private void BindButton()
        {
            if (button == null) button = GetComponent<Button>();
            if (button == null) return;

            button.onClick.RemoveListener(OnChestClicked);
            button.onClick.AddListener(OnChestClicked);
        }
    }
}
