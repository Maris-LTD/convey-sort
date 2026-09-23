using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Singletons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Games.Modules.Chest
{
    public class ChestRewardBubbleManager : MonoSingleton<ChestRewardBubbleManager>, IChestRewardBubble
    {
        [SerializeField] private RewardBubble bubblePrefab;
        [SerializeField] private Transform bubbleRoot;

        [SerializeField] private int preloadCount = 2;
        [SerializeField] private int maxVisibleBubbles = 3;

        private readonly Queue<RewardBubble> pool = new();
        private readonly List<RewardBubble> active = new();

        private Canvas bubbleCanvas;

        protected override void Awake()
        {
            base.Awake();

            bubbleCanvas = bubbleRoot.GetComponentInParent<Canvas>();

            for (int i = 0; i < preloadCount; i++)
            {
                CreatePoolItem();
            }
        }

        private void Update()
        {
            if (active.Count == 0)
                return;

            bool isPointerPressed = false;

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                isPointerPressed = true;

            if (Touchscreen.current != null && Touchscreen.current.press.wasPressedThisFrame)
                isPointerPressed = true;

            if (isPointerPressed && !IsPointerOverBubble())
            {
                HideAll();
            }
        }

        private bool IsPointerOverBubble()
        {
            Vector2 pointerPos = GetPointerPosition();

            foreach (var bubble in active)
            {
                RectTransform bubbleRect = (RectTransform)bubble.transform;
                if (RectTransformUtility.RectangleContainsScreenPoint(bubbleRect, pointerPos, bubbleCanvas.worldCamera))
                {
                    return true;
                }
            }

            return false;
        }

        private Vector2 GetPointerPosition()
        {
            if (Mouse.current != null)
                return Mouse.current.position.ReadValue();

            if (Touchscreen.current != null)
                return Touchscreen.current.position.ReadValue();

            return Vector2.zero;
        }

        private void HideAll()
        {
            List<RewardBubble> bubblesAtoCopy = new List<RewardBubble>(active);
            foreach (var bubble in bubblesAtoCopy)
            {
                ReleaseBubble(bubble);
            }
        }

        private void CreatePoolItem()
        {
            RewardBubble bubble = Instantiate(bubblePrefab, bubbleRoot);
            bubble.gameObject.SetActive(false);
            pool.Enqueue(bubble);
        }

        public void Show(List<RewardData> rewards, RectTransform sourceRect)
        {
            if (rewards == null || rewards.Count == 0)
                return;

            if (active.Count >= maxVisibleBubbles)
            {
                ReleaseBubble(active[0]);
            }

            RewardBubble bubble = GetBubble();
            bubble.gameObject.SetActive(true);
            bubble.transform.SetAsLastSibling();

            active.Add(bubble);

            RectTransform bubbleRect = (RectTransform)bubble.transform;
            ConvertTargetPosition(sourceRect, bubbleRect);

            bubble.Setup(rewards.ToArray(), bubbleRect);
        }

        private void ConvertTargetPosition(RectTransform sourceRect, RectTransform bubbleRect)
        {
            Vector3[] sourceCorners = new Vector3[4];
            sourceRect.GetWorldCorners(sourceCorners);

            Vector3 sourceWorldCenter = (sourceCorners[0] + sourceCorners[2]) * 0.5f;

            if (bubbleCanvas != null && bubbleCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                bubbleRect.position = sourceWorldCenter;
            }
            else if (bubbleCanvas != null)
            {
                Vector2 localPos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)bubbleCanvas.transform,
                    RectTransformUtility.WorldToScreenPoint(bubbleCanvas.worldCamera, sourceWorldCenter),
                    bubbleCanvas.worldCamera,
                    out localPos
                );
                bubbleRect.anchoredPosition = localPos;
            }
            else
            {
                bubbleRect.position = sourceWorldCenter;
            }
        }

        private RewardBubble GetBubble()
        {
            if (pool.Count > 0)
                return pool.Dequeue();

            CreatePoolItem();
            return pool.Dequeue();
        }

        public void ReleaseBubble(RewardBubble bubble)
        {
            if (bubble == null)
                return;

            active.Remove(bubble);
            bubble.Hide();

            pool.Enqueue(bubble);
        }
    }
}
