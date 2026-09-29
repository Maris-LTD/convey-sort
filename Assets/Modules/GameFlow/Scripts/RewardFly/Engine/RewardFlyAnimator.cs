using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardFlyAnimator : MonoBehaviour
    {
        [SerializeField] private RectTransform flyRoot;
        [SerializeField] private float presentScaleDuration = 0.2f;

        private readonly Dictionary<RectTransform, Queue<RectTransform>> _pools = new();

        private Camera _rootCamera;
        private bool _rootCameraResolved;

        private Camera RootCamera
        {
            get
            {
                if (!_rootCameraResolved)
                {
                    _rootCamera = UIFlyPosition.CanvasCamera(flyRoot);
                    _rootCameraResolved = true;
                }
                return _rootCamera;
            }
        }

        public void Preload(RewardDefinition def)
        {
            if (def == null || def.Prefab == null)
                return;

            Queue<RectTransform> pool = GetPool(def.Prefab);
            int have = pool.Count;
            for (int i = have; i < def.PoolPreload; i++)
                Release(def.Prefab, CreateItem(def.Prefab));
        }

        public void Fly(
            RewardDefinition def,
            Vector2 startPos,
            Vector2 startSize,
            RectTransform to,
            RewardSpawnPlan plan,
            float presentHold,
            float startDelay,
            Sprite iconOverride,
            string amountText,
            bool startAtSourceSize,
            Action<int> onItemArrived,
            Action onComplete)
        {
            if (def == null || def.Prefab == null || to == null || plan.IconCount == 0)
            {
                onComplete?.Invoke();
                return;
            }

            Vector2 targetPos = ToLocal(to);
            Vector2 targetSize = to.rect.size;

            int count = plan.IconCount;
            int completed = 0;
            for (int i = 0; i < count; i++)
            {
                int amount = plan.Amounts[i];
                FlySingle(def, startPos, targetPos, startSize, targetSize, startDelay + i * def.PerItemDelay, presentHold, amount, plan.ShowAmountText, iconOverride, amountText, startAtSourceSize, () =>
                {
                    onItemArrived?.Invoke(amount);
                    completed++;
                    if (completed >= count)
                        onComplete?.Invoke();
                });
            }
        }

        private void FlySingle(
            RewardDefinition def,
            Vector2 startPos,
            Vector2 targetPos,
            Vector2 startSize,
            Vector2 targetSize,
            float delay,
            float presentHold,
            int amount,
            bool showAmountText,
            Sprite iconOverride,
            string amountText,
            bool startAtSourceSize,
            Action onComplete)
        {
            RectTransform item = Get(def.Prefab);

            if (startAtSourceSize && startSize != Vector2.zero)
                item.sizeDelta = startSize;

            item.TryGetComponent(out RewardFlyItem flyItem);
            if (flyItem != null)
            {
                flyItem.SetAmount(amount, showAmountText, amountText);
                flyItem.SetSprite(iconOverride);
                flyItem.SetSize(item.sizeDelta);
            }

            item.anchoredPosition = startPos;

            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(delay);

            if (presentHold > 0f)
            {
                item.localScale = Vector3.zero;
                seq.Append(item.DOScale(1f, presentScaleDuration).SetEase(Ease.OutBack));
                seq.AppendInterval(presentHold);
            }
            else
            {
                // Item đã active từ trước khi hết delay → giấu đi, không thì nó đứng chờ lộ ở điểm xuất phát.
                item.localScale = delay > 0f ? Vector3.zero : Vector3.one;
                if (delay > 0f)
                    seq.AppendCallback(() => item.localScale = Vector3.one);
            }

            Vector2 scatterPos = startPos + UnityEngine.Random.insideUnitCircle * (def.ScatterRadius * (showAmountText ? 0 : 1));

            if (!showAmountText)
            {
                seq.Append(item.DOAnchorPos(scatterPos, def.ScatterDuration).SetEase(Ease.OutQuad));
                seq.Join(item.DOSizeDelta(startSize * 1.15f, def.ScatterDuration));
            }

            seq.Append(RewardFlyMotion.Create(def, item, scatterPos, targetPos));

            Tweener sizeTween = item.DOSizeDelta(targetSize, def.FlyDuration);
            if (flyItem != null)
                sizeTween.OnUpdate(() => flyItem.SetSize(item.sizeDelta));

            seq.Join(sizeTween);

            seq.OnComplete(() =>
            {
                Release(def.Prefab, item);
                onComplete?.Invoke();
            });
        }

        private Queue<RectTransform> GetPool(RectTransform prefab)
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                pool = new Queue<RectTransform>();
                _pools[prefab] = pool;
            }
            return pool;
        }

        private RectTransform Get(RectTransform prefab)
        {
            Queue<RectTransform> pool = GetPool(prefab);
            RectTransform item = pool.Count > 0 ? pool.Dequeue() : CreateItem(prefab);
            item.gameObject.SetActive(true);
            return item;
        }

        private static readonly Vector2 Center = new(0.5f, 0.5f);

        private RectTransform CreateItem(RectTransform prefab)
        {
            RectTransform item = Instantiate(prefab, flyRoot);
            item.anchorMin = Center;
            item.anchorMax = Center;
            item.pivot = Center;
            item.gameObject.SetActive(false);
            return item;
        }

        private void Release(RectTransform prefab, RectTransform item)
        {
            item.DOKill();
            item.gameObject.SetActive(false);
            GetPool(prefab).Enqueue(item);
        }

        public Vector2 ToLocal(RectTransform target)
        {
            return UIFlyPosition.ToLocalPoint(target, flyRoot, RootCamera);
        }

        public Vector2 ScreenToLocal(Vector2 screenPoint)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(flyRoot, screenPoint, RootCamera, out Vector2 local);
            return local - flyRoot.rect.center;
        }
    }
}
