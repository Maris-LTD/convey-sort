using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class CurrencyFlyController : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform flyRoot;

    [SerializeField] private CurrencyFlyConfig[] configs;

    [Header("Animation")]
    [SerializeField] private float scatterRadius = 120f;
    [SerializeField] private float scatterDuration = 0.15f;
    [SerializeField] private float flyDuration = 0.6f;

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
        Action onComplete)
    {
        int completed = 0;

        for (int i = 0; i < count; i++)
        {
            FlySingle(
                type,
                from,
                to,
                i * 0.03f,
                () =>
                {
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

        seq.Append(
            item.DOAnchorPos(
                scatterPos,
                scatterDuration)
            .SetEase(Ease.OutQuad));

        seq.AppendCallback(() =>
        {
            Vector3[] path =
            {
                scatterPos,
                (scatterPos + targetPos) * 0.5f + Vector2.up * 250f,
                targetPos
            };

            item.DOPath(
                    path,
                    flyDuration,
                    PathType.CatmullRom)
                .SetEase(Ease.InQuad);
        });

        seq.AppendInterval(flyDuration);

        seq.OnComplete(() =>
        {
            Release(type, item);
            onComplete?.Invoke();
        });
    }

    private Vector2 GetLocalPosition(RectTransform target)
    {
        Vector2 screenPoint =
            RectTransformUtility.WorldToScreenPoint(
                UICamera,
                target.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            flyRoot,
            screenPoint,
            UICamera,
            out Vector2 localPoint);

        return localPoint;
    }
}