using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace MNV.Weekly
{
     [PopupPath("UI/Popups/WeeklyRewardPopup")]
  public class WeeklyRewardPopup : PopupBase
  {
      [Header("UI")]
      [SerializeField] private TMP_Text title;
      [SerializeField] private RectTransform chest;
      [SerializeField] private RectTransform chestTargetPoint;
      [SerializeField] private RectTransform rewardContainer;
      [SerializeField] private Button btnClaim;
      [SerializeField] private Canvas popupCanvas; // canvas của PopupManager

      [Header("Chest Open")]
      [Tooltip("Backend animation mở chest. Gán ChestSpriteAnimation, AnimatorChestAnimation, " +
               "hoặc bất kỳ ChestAnimationBase nào. Đổi backend chỉ cần thay component, không sửa code.")]
      [SerializeField] private ChestAnimationBase chestAnimation;
      [Tooltip("Thời gian mở dùng cho fallback punch scale khi chưa gán chestAnimation.")]
      [SerializeField] private float chestOpenDuration = 0.35f;

      [Header("Prefab & Config")]
      [SerializeField] private RewardItemUI rewardItemPrefab;
      [SerializeField] private RewardSpriteConfig spriteConfig;

      [Header("Animation - Chest Fly")]
      [Tooltip("Thời gian chest bay từ leaderboard tới giữa popup. Tăng lên (vd 1.0-1.4) để thấy rõ đường đi.")]
      [SerializeField] private float chestFlyDuration = 1.1f;
      [Tooltip("Ease bay. InOutSine/OutCubic cho đường đi mượt dễ nhìn; OutBack sẽ nảy ở cuối.")]
      [SerializeField] private Ease chestFlyEase = Ease.InOutSine;
      [SerializeField] private float chestScaleFrom = 0.5f;
      [Tooltip("Giữ rương ĐÓNG bao lâu sau khi bay tới, trước khi rung/mở - để người chơi kịp nhìn thấy rương đóng.")]
      [SerializeField] private float closedHoldDuration = 0.45f;

      [Header("Animation - Chest Shake")]
      [SerializeField] private float shakeDuration = 0.4f;
      [SerializeField] private float shakeStrength = 12f;
      [SerializeField] private int shakeVibrato = 20;

      [Header("Animation - Reward Fly")]
      [SerializeField] private float itemFlyDuration = 0.5f;
      [SerializeField] private Ease itemFlyEase = Ease.OutCubic;
      [SerializeField] private float itemStagger = 0.07f;
      [SerializeField] private float flyRadius = 230f;
      [Tooltip("Bán kính nở thêm cho mỗi item để nhiều quà không bị chen chúc (học theo CircleFanPattern)")]
      [SerializeField] private float radiusPerExtraItem = 20f;
      [SerializeField, Range(0f, 360f)] private float fanArcDegrees = 150f;
      [Tooltip("Hệ số giãn cách tối thiểu giữa 2 item cạnh nhau (1 = chạm nhau, 1.15 = cách 15%). " +
               "Bán kính fan tự tăng để đảm bảo item KHÔNG chồng lên nhau dù có nhiều quà.")]
      [SerializeField] private float itemSpacing = 1.15f;

      [Header("Animation - Claim Button")]
      [SerializeField] private float claimShowDuration = 0.3f;

      private const string NoAdsString = "No Ads";

      private readonly List<RewardItemUI> itemPool = new();

      private Vector2 sourceScreenPos;
      private RewardData[] rewards = Array.Empty<RewardData>();
      private int chestRank = 1;
      private Action onClaim;

      private Sequence seq;
      private bool sequenceFinished;

      public override void Init()
      {
          btnClaim.onClick.AddListener(OnClickClaim);
      }

      /// <summary>
      /// Gọi TRƯỚC khi Show() (dùng PopupManager.Instance.Get&lt;WeeklyRewardPopup&gt;()).
      /// </summary>
      /// <param name="leaderboardChestScreenPos">
      /// Vị trí chest trên leaderboard ở SCREEN SPACE:
      /// RectTransformUtility.WorldToScreenPoint(leaderboardCamera, chestRect.position).
      /// </param>
      /// <param name="weeklyRewards">Danh sách quà (LeaderboardRewardData.ToRewardDataArray()).</param>
      /// <param name="rank">Rank của người chơi - dùng để chọn bộ frame chest khớp với rankChest trên leaderboard (ChestUI).</param>
      /// <param name="onClaimCallback">Được gọi khi bấm Claim - thực hiện cộng quà vào data tại đây.</param>
      public void Setup(Vector2 leaderboardChestScreenPos, RewardData[] weeklyRewards, int rank = 1, Action onClaimCallback = null)
      {
          sourceScreenPos = leaderboardChestScreenPos;
          rewards = weeklyRewards ?? Array.Empty<RewardData>();
          chestRank = rank;
          onClaim = onClaimCallback;
      }

      public override void Show()
      {
          if (IsShowing)
              return;

          IsShowing = true;
          gameObject.SetActive(true);
          Refresh();

          // Không dùng intro scale mặc định của PopupBase:
          // content phải giữ scale = 1 để đo vị trí world chính xác khi chest bay
          // (cùng lý do RewardPopup override Show()).
          content.localScale = Vector3.one;

          bgCanvasGroup.DOKill();
          bgCanvasGroup.alpha = 0f;
          bgCanvasGroup.DOFade(1f, 0.2f);

          PlaySequence();
      }

      public override void Hide()
      {
          if (!IsShowing)
              return;

          KillSequence();
          base.Hide();
      }

      // ===================== Sequence =====================

      private void PlaySequence()
      {
          KillSequence();
          sequenceFinished = false;

          HideAllItems();
          btnClaim.transform.localScale = Vector3.zero;
          btnClaim.interactable = false;

          // ----- Convert vị trí chest leaderboard (screen space) -> local trong content -----
          RectTransform contentRect = content;
          Camera cam = popupCanvas != null && popupCanvas.renderMode != RenderMode.ScreenSpaceOverlay
              ? popupCanvas.worldCamera
              : null;

          RectTransformUtility.ScreenPointToLocalPointInRectangle(
              contentRect, sourceScreenPos, cam, out Vector2 startLocal);

          chest.localPosition = startLocal;
          chest.localRotation = Quaternion.identity;
          chest.localScale = Vector3.one * chestScaleFrom;

          // Chọn bộ frame theo rank và đưa chest về frame đóng trước khi chạy sequence
          if (chestAnimation != null)
          {
              chestAnimation.SetTier(chestRank);
              chestAnimation.ResetToClosed();
          }

          Vector3 chestTargetLocal = contentRect.InverseTransformPoint(chestTargetPoint.position);

          // ----- Chuẩn bị items trước (scale 0 = invisible) để skip được toàn bộ sequence -----
          // Origin của item tính trong không gian của rewardContainer.
          Vector3 originInContainer = rewardContainer.InverseTransformPoint(chestTargetPoint.position);
          // Chuẩn bị (và set size) items TRƯỚC, rồi mới tính fan để biết đường kính item thực tế -> canh không chồng nhau.
          PrepareItems(originInContainer);
          Vector3[] targets = CalculateFanPositions(rewards.Length, originInContainer, GetPreparedItemDiameter());

          // ----- Build sequence -----
          seq = DOTween.Sequence();

          // Phase 1: chest bay từ vị trí leaderboard lên giữa popup
          seq.Append(chest.DOLocalMove(chestTargetLocal, chestFlyDuration).SetEase(chestFlyEase));
          seq.Join(chest.DOScale(1f, chestFlyDuration).SetEase(chestFlyEase));

          // Phase 1b: giữ rương ĐÓNG 1 nhịp để người chơi kịp nhìn thấy rương đang đóng
          if (closedHoldDuration > 0f)
              seq.AppendInterval(closedHoldDuration);

          // Phase 2: rung (báo hiệu, vẫn đóng) rồi mới mở rương
          // Thời gian mở rương: theo backend animation nếu có, không thì theo chestOpenDuration
          float openDuration = chestAnimation != null && chestAnimation.Duration > 0f
              ? chestAnimation.Duration
              : chestOpenDuration;

          seq.Append(chest.DOShakeRotation(shakeDuration, new Vector3(0f, 0f, shakeStrength), shakeVibrato));
          seq.AppendCallback(PlayChestOpen);
          seq.AppendInterval(openDuration);

          // Phase 3: reward bay ra theo hình quạt (stagger từng item) - CHỈ sau khi rương mở xong
          float rewardsStart = chestFlyDuration + closedHoldDuration + shakeDuration + openDuration;
          for (int i = 0; i < rewards.Length; i++)
          {
              RectTransform itemRect = (RectTransform)itemPool[i].transform;
              float startAt = rewardsStart + i * itemStagger;

              seq.Insert(startAt, itemRect.DOLocalMove(targets[i], itemFlyDuration).SetEase(itemFlyEase));
              seq.Insert(startAt, itemRect.DOScale(1f, itemFlyDuration).SetEase(Ease.OutBack));
          }

          // Phase 4: hiện nút Claim
          float claimStart = rewardsStart + itemFlyDuration + Mathf.Max(0, rewards.Length - 1) * itemStagger;
          seq.Insert(claimStart, btnClaim.transform.DOScale(1f, claimShowDuration).SetEase(Ease.OutBack));

          seq.OnComplete(OnSequenceComplete);
          seq.SetLink(gameObject);
      }

      private void PlayChestOpen()
      {
          if (chestAnimation != null)
          {
              chestAnimation.Play();
          }
          else
          {
              // Fallback: chưa gán chestAnimation thì punch scale cho cảm giác bật nắp
              chest.DOPunchScale(Vector3.one * 0.18f, chestOpenDuration, 8, 0.8f).SetLink(gameObject);
          }
      }

      private void OnSequenceComplete()
      {
          sequenceFinished = true;
          btnClaim.interactable = true;
      }
      private void OnClickClaim()
      {
          if (!sequenceFinished)
              return;

          onClaim?.Invoke();
          onClaim = null;

          Hide();
      }

      private void KillSequence()
      {
          seq?.Kill();
          seq = null;
          chest.DOKill();
      }

      // ===================== Items =====================

      private void PrepareItems(Vector3 originLocal)
      {
          ItemSize size = GetItemSize(rewards.Length);

          for (int i = 0; i < rewards.Length; i++)
          {
              RewardItemUI item = GetItem(i);
              SetupItem(item, rewards[i], size);

              RectTransform rect = (RectTransform)item.transform;
              rect.localPosition = originLocal;
              rect.localScale = Vector3.zero;

              item.gameObject.SetActive(true);
          }
      }

      private Vector3[] CalculateFanPositions(int count, Vector3 center, float itemDiameter)
      {
          var positions = new Vector3[count];
          if (count == 0)
              return positions;

          float baseRadius = flyRadius + (count - 1) * radiusPerExtraItem;

          if (count == 1)
          {
              positions[0] = center + new Vector3(0f, baseRadius, 0f);
              return positions;
          }

          // Xòe quạt đối xứng quanh hướng thẳng lên (90 độ)
          float halfArc = fanArcDegrees * 0.5f;
          float stepRad = fanArcDegrees * Mathf.Deg2Rad / (count - 1);

          // Bán kính tối thiểu để 2 item cạnh nhau (cách nhau góc stepRad) không chồng lên nhau:
          // chord = 2*R*sin(step/2) >= itemDiameter * itemSpacing  ->  R >= (itemDiameter*itemSpacing/2) / sin(step/2)
          float minChord = itemDiameter * Mathf.Max(1f, itemSpacing);
          float radiusNoOverlap = stepRad > 0.0001f
              ? minChord * 0.5f / Mathf.Sin(stepRad * 0.5f)
              : baseRadius;

          float radius = Mathf.Max(baseRadius, radiusNoOverlap);

          for (int i = 0; i < count; i++)
          {
              float t = (float)i / (count - 1);
              float angleDeg = 90f + Mathf.Lerp(halfArc, -halfArc, t);
              float rad = angleDeg * Mathf.Deg2Rad;
              positions[i] = center + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;
          }

          return positions;
      }

      // Đường kính item đã chuẩn bị (tất cả item trong popup dùng chung 1 size theo số lượng quà).
      private float GetPreparedItemDiameter()
      {
          if (rewards.Length == 0 || itemPool.Count == 0)
              return 0f;

          Vector2 size = ((RectTransform)itemPool[0].transform).sizeDelta;
          return Mathf.Max(size.x, size.y);
      }

      // Copy pattern từ RewardPopup: xử lý hiển thị đặc biệt cho Live (giờ) và RemoveAds
      private void SetupItem(RewardItemUI item, RewardData reward, ItemSize size)
      {
          if (reward.itemType == ItemType.Live)
          {
              int min = reward.amount;
              string timer = min < 60 ? min + "h" : min / 60 + "h";
              item.Setup(size, GetSprite(reward.itemType), timer);
          }
          else if (reward.itemType == ItemType.RemoveAds)
          {
              item.Setup(size, GetSprite(reward.itemType), NoAdsString);
          }
          else
          {
              item.Setup(size, GetSprite(reward.itemType), reward.amount.ToString());
          }
      }

      private RewardItemUI GetItem(int index)
      {
          if (index < itemPool.Count)
              return itemPool[index];

          RewardItemUI item = Instantiate(rewardItemPrefab, rewardContainer);
          item.gameObject.SetActive(false);
          itemPool.Add(item);

          return item;
      }

      private void HideAllItems()
      {
          foreach (var item in itemPool)
          {
              item.gameObject.SetActive(false);
          }
      }

      private Sprite GetSprite(ItemType itemType)
      {
          if (spriteConfig != null)
              return spriteConfig.GetSprite(itemType);
          return null;
      }

      private ItemSize GetItemSize(int num)
      {
          if (num < 2) return ItemSize.large;
          if (num < 3) return ItemSize.medium;
          if (num < 10) return ItemSize.small;

          return ItemSize.medium;
      }
  }
}