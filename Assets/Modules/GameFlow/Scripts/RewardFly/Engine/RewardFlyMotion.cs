using DG.Tweening;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class RewardFlyMotion
    {
        private static readonly Vector2 BezierStartOffset = new(-220f, -60f);
        private static readonly Vector2 BezierTargetOffset = new(0f, 220f);

        public static Tweener Create(RewardDefinition def, RectTransform item, Vector2 startPos, Vector2 targetPos)
        {
            Tweener tween;
            switch (def.Motion)
            {
                case FlyMotionType.Linear:
                    tween = item.DOAnchorPos(targetPos, def.FlyDuration);
                    break;
                case FlyMotionType.ParabolaUp:
                    tween = Parabola(item, startPos, targetPos, def.ParabolaHeight, def.FlyDuration);
                    break;
                case FlyMotionType.ParabolaDown:
                    tween = Parabola(item, startPos, targetPos, -def.ParabolaHeight, def.FlyDuration);
                    break;
                default:
                    tween = Bezier(item, startPos, targetPos, def.FlyDuration);
                    break;
            }

            return ApplyEase(tween, def.FlyCurve);
        }

        private static Tweener Bezier(RectTransform item, Vector2 startPos, Vector2 targetPos, float duration)
        {
            Vector2 control1 = startPos + BezierStartOffset;
            Vector2 control2 = targetPos - BezierTargetOffset;

            float progress = 0f;
            return DOTween.To(() => progress, x => progress = x, 1f, duration)
                .OnUpdate(() =>
                {
                    float u = 1f - progress;
                    float tt = progress * progress;
                    float uu = u * u;

                    item.anchoredPosition =
                        (uu * u * startPos) +
                        (3f * uu * progress * control1) +
                        (3f * u * tt * control2) +
                        (tt * progress * targetPos);
                });
        }

        private static Tweener Parabola(RectTransform item, Vector2 startPos, Vector2 targetPos, float height, float duration)
        {
            float progress = 0f;
            return DOTween.To(() => progress, x => progress = x, 1f, duration)
                .OnUpdate(() =>
                {
                    float arc = 4f * height * progress * (1f - progress);
                    item.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, progress) + new Vector2(0f, arc);
                });
        }

        private static Tweener ApplyEase(Tweener tween, AnimationCurve curve)
        {
            if (curve != null && curve.length > 1)
                return tween.SetEase(curve);

            return tween.SetEase(Ease.InOutQuad);
        }
    }
}
