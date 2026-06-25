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

            Vector3 collectionPivot = Vector3.zero;
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                collectionPivot = mainCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 10f));
                collectionPivot.z = moverView.transform.position.z;
            }

            Vector3 endValue = collectionPivot + new Vector3(
                Random.Range(-0.4f, 0.4f),
                Random.Range(-0.4f, 0.4f),
                0f);

            var seq = DOTween.Sequence();
            _removeSequences.Add(seq);
            seq.Append(moverView.transform.DOJumpCustom(endValue, -Vector3.forward, 3f, 1, 0.8f));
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
