using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class MoverCoverController : IDisposable
    {
        private const float ShrinkFactor = 0.5f;
        private const float RevealDuration = 0.3f;

        private class Target
        {
            public GameObject go;
            public Vector3 originalScale;
            public Tween tween;
            public readonly List<Renderer> hiddenRenderers = new();
        }

        private readonly List<Target> _targets = new();
        private IHolderCoverModifier _cover;
        private MoverCoverMode _mode;

        public bool IsCovered { get; private set; }

        public void Bind(Mover mover)
        {
            var holder = mover?.GetHolder?.Invoke();
            if (holder == null) return;

            foreach (var mod in holder.Modifiers)
            {
                if (mod is not IHolderCoverModifier cover) continue;
                if (cover.IsUnlocked || cover.CoverMode == MoverCoverMode.None) continue;

                _cover = cover;
                _mode = cover.CoverMode;
                IsCovered = true;
                cover.OnUnlocked += HandleUnlocked;
                break;
            }
        }

        public void Register(GameObject go)
        {
            if (go == null || !IsCovered || Find(go) != null) return;

            var target = new Target { go = go, originalScale = go.transform.localScale };
            _targets.Add(target);
            ApplyCover(target);
        }

        // Must be called before the owner returns a visual to the pool, otherwise Dispose would
        // re-activate / re-scale an object that already belongs to another owner.
        public void Unregister(GameObject go)
        {
            var target = Find(go);
            if (target == null) return;

            RestoreImmediate(target);
            _targets.Remove(target);
        }

        public void Dispose()
        {
            Unsubscribe();

            foreach (var target in _targets)
            {
                RestoreImmediate(target);
            }
            _targets.Clear();
            IsCovered = false;
        }

        private Target Find(GameObject go)
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                if (_targets[i].go == go) return _targets[i];
            }

            return null;
        }

        private void ApplyCover(Target target)
        {
            target.tween?.Kill();
            target.tween = null;

            switch (_mode)
            {
                case MoverCoverMode.Hide:
                    HideRenderers(target);
                    break;
                case MoverCoverMode.Shrink:
                    target.go.transform.localScale = target.originalScale * ShrinkFactor;
                    break;
            }
        }

        // Renderers instead of SetActive: disabling the GameObject would kill MonoBehaviours that only
        // run once (e.g. AutoCameraFacing unsubscribes in OnDisable and then misses LevelSetUpEvent).
        private static void HideRenderers(Target target)
        {
            target.hiddenRenderers.Clear();
            var renderers = target.go.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                if (renderer == null || !renderer.enabled) continue;
                renderer.enabled = false;
                target.hiddenRenderers.Add(renderer);
            }
        }

        private static void ShowRenderers(Target target)
        {
            foreach (var renderer in target.hiddenRenderers)
            {
                if (renderer != null) renderer.enabled = true;
            }
            target.hiddenRenderers.Clear();
        }

        private void HandleUnlocked(bool immediate)
        {
            Unsubscribe();
            IsCovered = false;

            foreach (var target in _targets)
            {
                Reveal(target, immediate);
            }
        }

        private void Reveal(Target target, bool immediate)
        {
            target.tween?.Kill();
            target.tween = null;
            if (target.go == null) return;

            if (_mode == MoverCoverMode.Hide)
            {
                ShowRenderers(target);
                return;
            }

            if (immediate)
            {
                target.go.transform.localScale = target.originalScale;
                return;
            }

            target.tween = target.go.transform
                .DOScale(target.originalScale, RevealDuration)
                .SetEase(Ease.OutBack);
        }

        private void RestoreImmediate(Target target)
        {
            target.tween?.Kill();
            target.tween = null;
            if (target.go == null) return;

            if (_mode == MoverCoverMode.Hide)
            {
                ShowRenderers(target);
                return;
            }

            target.go.transform.localScale = target.originalScale;
        }

        private void Unsubscribe()
        {
            if (_cover == null) return;
            _cover.OnUnlocked -= HandleUnlocked;
            _cover = null;
        }
    }
}
