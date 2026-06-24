using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public class CurrencyFlyController : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform flyRoot;

        [SerializeField] private CurrencyFlyConfig[] configs;

        [Header("Animation")]
        [SerializeField] private float scatterRadius = 300f;
        [SerializeField] private float scatterDuration = 0.4f;
        [SerializeField] private float flyDuration = 0.9f;

        private readonly Dictionary<CurrencyType, Queue<RectTransform>> pools = new();
        private readonly Dictionary<CurrencyType, RectTransform> prefabs = new();

        private Camera UICamera => canvas.worldCamera;

        private void Awake()
        {
            foreach (var config in configs)
            {
                prefabs[config.type] = config.prefab;
                pools[config.type] = new Queue<RectTransform>();

                for (int i = 0; i < 20; i++)
                {
                    CreateItem(config.type);
                }
            }
        }

        private RectTransform CreateItem(CurrencyType type)
        {
            RectTransform item =
                Instantiate(prefabs[type], flyRoot);

            item.gameObject.SetActive(false);

            pools[type].Enqueue(item);

            return item;
        }

        private RectTransform Get(CurrencyType type)
        {
            if (pools[type].Count == 0)
            {
                CreateItem(type);
            }

            RectTransform item = pools[type].Dequeue();

            item.gameObject.SetActive(true);

            return item;
        }

        private void Release(
            CurrencyType type,
            RectTransform item)
        {
            item.DOKill();

            item.gameObject.SetActive(false);

            pools[type].Enqueue(item);
        }

        public void Fly(
            CurrencyType type,
            RectTransform from,
            RectTransform to,
            int count,
            Action onItemArrived,
            Action onComplete)
        {
            int completed = 0;

            for (int i = 0; i < count; i++)
            {
                FlySingle(
                    type,
                    from,
                    to,
                    i * 0.05f,
                    () =>
                    {
                        onItemArrived?.Invoke();

                        completed++;

                        if (completed >= count)
                        {
                            onComplete?.Invoke();
                        }
                    });
            }
        }

        private void FlySingle(
            CurrencyType type,
            RectTransform from,
            RectTransform to,
            float delay,
            Action onComplete)
        {
            RectTransform item = Get(type);

            Vector2 startPos = GetLocalPosition(from);
            Vector2 targetPos = GetLocalPosition(to);

            item.anchoredPosition = startPos;
            item.localScale = Vector3.one;

            Vector2 scatterPos =
                startPos +
                UnityEngine.Random.insideUnitCircle * scatterRadius;

            Sequence seq = DOTween.Sequence();

            seq.AppendInterval(delay);

            // Scatter
            seq.Append(
                item.DOAnchorPos(
                    scatterPos,
                    scatterDuration)
                .SetEase(Ease.OutQuad));

            seq.Join(
                item.DOScale(
                    1.15f,
                    scatterDuration));


            // Fly
            if (type == CurrencyType.Coin)
            {
                Vector2 control1 = startPos + new Vector2(-600, 50f);
                Vector2 control2 = targetPos - new Vector2(0, 400f);

                float progress = 0f;
                seq.Append(
                    DOTween.To(() => progress, x => progress = x, 1f, flyDuration)
                        .SetEase(Ease.InOutQuad) // Dùng InOut cho mượt cả đầu và cuối
                        .OnUpdate(() =>
                        {
                            float u = 1 - progress;
                            float tt = progress * progress;
                            float uu = u * u;

                            // Công thức Cubic Bezier
                            Vector2 currentPos = (uu * u * startPos) +
                                                 (3 * uu * progress * control1) +
                                                 (3 * u * tt * control2) +
                                                 (tt * progress * targetPos);
                            item.anchoredPosition = currentPos;
                        })
                );
            }
            else
            {
                seq.Append(item.DOAnchorPos(targetPos, flyDuration).SetEase(Ease.InQuad));
            }

            seq.Join(
                item.DOScale(
                    0.8f,
                    flyDuration));

            seq.OnComplete(() =>
            {
                Release(type, item);
                onComplete?.Invoke();
            });
        }

        private Vector2 GetLocalPosition(RectTransform target)
        {
            return flyRoot.InverseTransformPoint(target.position);
        }
    }
}