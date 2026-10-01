using UnityEngine;

namespace Games.Modules.Chest
{
    public class RewardBubblePositioner
    {
        private const float EDGE_MARGIN = 30f;

        public void PositionBubble(RectTransform bubbleRect, RectTransform targetRect, Canvas canvas)
        {
            if (bubbleRect == null || targetRect == null || canvas == null)
                return;

            Vector3[] targetCorners = new Vector3[4];
            targetRect.GetWorldCorners(targetCorners);

            Vector3[] canvasCorners = new Vector3[4];
            ((RectTransform)canvas.transform).GetWorldCorners(canvasCorners);

            float canvasLeft = canvasCorners[0].x;
            float canvasRight = canvasCorners[2].x;
            float canvasBottom = canvasCorners[0].y;
            float canvasTop = canvasCorners[2].y;

            RectTransform canvasRect = (RectTransform)canvas.transform;
            Vector2 bubbleSize = bubbleRect.sizeDelta;

            float targetCenterX = (targetCorners[0].x + targetCorners[2].x) * 0.5f;
            float targetTop = targetCorners[1].y;
            float targetBottom = targetCorners[0].y;

            Vector3 bubblePosition = Vector3.zero;
            Vector2 bubblePivot = new Vector2(0.5f, 0.5f);

            // Try show below
            float posYBelow = targetBottom - bubbleSize.y * 0.5f;
            if (posYBelow - bubbleSize.y * 0.5f >= canvasBottom + EDGE_MARGIN)
            {
                bubblePosition.y = posYBelow;
                bubblePivot.y = 0.5f;
            }
            // Try show above
            else if (targetTop + bubbleSize.y * 0.5f <= canvasTop - EDGE_MARGIN)
            {
                bubblePosition.y = targetTop + bubbleSize.y * 0.5f;
                bubblePivot.y = 0.5f;
            }
            // Fallback: center vertically
            else
            {
                bubblePosition.y = (canvasBottom + canvasTop) * 0.5f;
                bubblePivot.y = 0.5f;
            }

            // Horizontal positioning
            float posXCenter = targetCenterX;
            float leftBound = canvasLeft + EDGE_MARGIN + bubbleSize.x * 0.5f;
            float rightBound = canvasRight - EDGE_MARGIN - bubbleSize.x * 0.5f;

            if (posXCenter >= leftBound && posXCenter <= rightBound)
            {
                bubblePosition.x = posXCenter;
                bubblePivot.x = 0.5f;
            }
            else if (posXCenter < leftBound)
            {
                bubblePosition.x = leftBound;
                bubblePivot.x = 0.5f;
            }
            else
            {
                bubblePosition.x = rightBound;
                bubblePivot.x = 0.5f;
            }

            bubbleRect.pivot = bubblePivot;
            bubbleRect.position = bubblePosition;
        }
    }
}
