using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Chest
{
    [Serializable]
    public class BubbleGroups
    {
        public MonoBehaviour animator;
        public Transform content;
    }

    public class RewardBubble : MonoBehaviour
    {
        [SerializeField] private BubbleGroups topLeftGroup;
        [SerializeField] private BubbleGroups topRightGroup;
        [SerializeField] private BubbleGroups bottomLeftGroup;
        [SerializeField] private BubbleGroups bottomRightGroup;

        [SerializeField] private LayoutGroup layoutGroup;

        [Inject] private readonly IRewardItemFactory _itemFactory;

        private readonly List<IRewardItemView> itemPool = new();
        private Canvas canvas;
        private BubbleGroups currentGroup;

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
        }

        public void Setup(RewardData[] rewards, RectTransform targetRect)
        {
            HideAllItems();
            ClearPool();

            BubbleGroups selectedGroup = SelectBubbleGroup(targetRect);
            currentGroup = selectedGroup;

            for (int i = 0; i < rewards.Length; i++)
            {
                IRewardItemView item = GetItem(i, selectedGroup.content);
                item.Bind(rewards[i], RewardItemSize.Medium);
                item.Rect.gameObject.SetActive(true);
            }

            Canvas.ForceUpdateCanvases();
            Show();
        }

        public void Hide()
        {
            if (currentGroup != null && currentGroup.animator != null)
            {
                currentGroup.animator.GetComponent<IBubbleAnimator>()?.Hide();
            }
        }

        private void Show()
        {
            topLeftGroup.animator?.gameObject.SetActive(false);
            topRightGroup.animator?.gameObject.SetActive(false);
            bottomLeftGroup.animator?.gameObject.SetActive(false);
            bottomRightGroup.animator?.gameObject.SetActive(false);
            
            if (currentGroup != null && currentGroup.animator != null)
            {
                currentGroup.animator.gameObject.SetActive(true);
                currentGroup.animator.GetComponent<IBubbleAnimator>()?.Show();
            }
        }

        private BubbleGroups SelectBubbleGroup(RectTransform targetRect)
        {
            if (canvas == null)
                return topLeftGroup;

            RectTransform canvasRect = (RectTransform)canvas.transform;

            Vector3[] targetCorners = new Vector3[4];
            targetRect.GetWorldCorners(targetCorners);

            Vector3[] canvasCorners = new Vector3[4];
            canvasRect.GetWorldCorners(canvasCorners);

            float targetCenterX = (targetCorners[0].x + targetCorners[2].x) * 0.5f;
            float targetCenterY = (targetCorners[0].y + targetCorners[2].y) * 0.5f;
            float canvasCenterWorldX = (canvasCorners[0].x + canvasCorners[2].x) * 0.5f;
            float canvasCenterWorldY = (canvasCorners[0].y + canvasCorners[2].y) * 0.5f;

            bool isRight = targetCenterX > canvasCenterWorldX;
            bool isTop = targetCenterY > canvasCenterWorldY;

            if (isTop && isRight)
                return topRightGroup;
            if (isTop)
                return topLeftGroup;
            if (isRight)
                return bottomRightGroup;
            return bottomLeftGroup;
        }

        private IRewardItemView GetItem(int index, Transform parentContent)
        {
            if (index < itemPool.Count)
                return itemPool[index];

            IRewardItemView item = _itemFactory.Create(parentContent, RewardItemStyle.Compact);
            item.Rect.gameObject.SetActive(false);
            itemPool.Add(item);

            return item;
        }

        private void HideAllItems()
        {
            foreach (var item in itemPool)
            {
                item.Rect.gameObject.SetActive(false);
            }
        }

        private void ClearPool()
        {
            foreach (var item in itemPool)
            {
                Destroy(item.Rect.gameObject);
            }
            itemPool.Clear();
        }
    }
}
