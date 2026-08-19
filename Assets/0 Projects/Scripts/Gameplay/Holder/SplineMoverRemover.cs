using System.Collections.Generic;
using BallSort.Common.Pooling;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using BallSort.Utils;
using Random = UnityEngine.Random;

namespace BallSort.Gameplay
{
    public class SplineMoverRemover : MonoBehaviour
    {
        [Inject] private readonly ISpawner _spawner;

        private IGameplayRegistry _registry;
        private readonly List<Sequence> _removeSequences = new();

        public void Initialize(IGameplayRegistry registry)
        {
            _registry = registry;
        }

        public bool RemoveByColor(SplineMoverTracker tracker, int colorId)
        {
            if (tracker == null) return false;

            bool removedAny = false;
            foreach (var mover in tracker.GetMoversOnSplines())
            {
                if (mover == null || mover.TrueColorId != colorId) continue;
                // Camo ball không tương tác với Remove Color.
                if (CamouflageMoverModifier.IsCamouflagedMover(mover)) continue;

                var moverView = _registry != null ? _registry.GetMoverView(mover) : null;

                tracker.RemoveOnSplineMover(mover);

                if (moverView != null)
                {
                    Animate(moverView);
                }

                mover.Dispose();
                removedAny = true;
            }

            return removedAny;
        }

        private void Animate(MoverView moverView)
        {
            if (moverView.movement != null)
            {
                moverView.movement.StopMoving();
            }

            Vector3 targetPos = moverView.transform.position - Vector3.forward * 1.5f;

            var seq = DOTween.Sequence();
            _removeSequences.Add(seq);
            seq.Append(moverView.transform.DOMove(targetPos, 0.4f).SetEase(Ease.OutQuad));
            seq.Append(moverView.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack));
            seq.OnComplete(() =>
            {
                _removeSequences.Remove(seq);
                moverView.Unbind(_registry);
                if (_spawner != null)
                {
                    _spawner.Return(moverView.gameObject);
                }
            });
        }

        public void KillAll()
        {
            for (int i = _removeSequences.Count - 1; i >= 0; i--)
            {
                _removeSequences[i]?.Kill();
            }
            _removeSequences.Clear();
        }

        private void OnDestroy()
        {
            KillAll();
        }
    }
}
