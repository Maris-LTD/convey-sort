using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Board;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    // Groups the two ball views of a Long pair and (when art is present) spawns a single capsule
    // connector that spans them. Mirrors FrozenMoverViewModifier: static per-group context that
    // survives level boundaries, cleaned up by ResetAll on teardown.
    public class LongMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private class GroupViewContext
        {
            public LongMoverView capsule;
            public LongMoverView capsuleHalf;
            public readonly List<MoverView> moverViews = new();
            public LongMoverGroup group;
        }

        private static readonly Dictionary<int, GroupViewContext> ActiveContexts = new();

        private const string CapsulePath = "Mechanics/LongMover";

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IBoardService _boardService;

        private int _groupId = -1;
        private MoverView _view;

        // Static context survives scene/level boundaries; owner resets on level teardown.
        public static void ResetAll(ISpawner spawner)
        {
            foreach (var ctx in ActiveContexts.Values)
            {
                ReturnCapsules(ctx, spawner);
                ctx.moverViews.Clear();
            }
            ActiveContexts.Clear();
            LongMoverSeamCatchUp.Clear();
        }

        public void Bind(MoverView view, Mover model)
        {
            _view = view;

            var mod = model.Modifiers.OfType<LongMoverModifier>().FirstOrDefault();
            if (mod?.Group == null) return;

            _view.Display.enabled = false;

            _groupId = mod.GroupId;

            if (!ActiveContexts.TryGetValue(_groupId, out var ctx))
            {
                ctx = new GroupViewContext { group = mod.Group };
                ActiveContexts[_groupId] = ctx;
            }

            if (!ctx.moverViews.Contains(view))
            {
                ctx.moverViews.Add(view);
            }

            TrySpawnCapsule(ctx);
        }

        private void TrySpawnCapsule(GroupViewContext ctx)
        {
            if (ctx.moverViews.Count < 2) return;
            if (ctx.capsule != null && ctx.capsuleHalf != null) return;

            var prefab = Resources.Load<GameObject>(CapsulePath);
            if (prefab == null) return; // Null-safe: art not authored yet -> balls still travel, just no connector.

            var pos = ctx.moverViews[0].transform.position;

            if (ctx.capsule == null)
            {
                ctx.capsule = SpawnCapsule(prefab, pos);
                if (ctx.capsule == null) return;

                var front = ResolveFront(ctx);
                var back = ctx.moverViews.FirstOrDefault(v => v != front) ?? ctx.moverViews[0];
                ctx.capsule.Bind(front, back, new LongMoverSeamDetector(_boardService));
            }

            ctx.capsuleHalf = SpawnCapsule(prefab, pos);
            ctx.capsule.AttachSeamHalf(ctx.capsuleHalf);
        }

        private LongMoverView SpawnCapsule(GameObject prefab, Vector3 position)
        {
            var go = _spawner != null
                ? _spawner.Spawn(prefab, position, Quaternion.identity, null)
                : Instantiate(prefab, position, Quaternion.identity);

            return go != null ? go.GetComponent<LongMoverView>() : null;
        }

        private static void ReturnCapsules(GroupViewContext ctx, ISpawner spawner)
        {
            if (ctx.capsule != null)
            {
                if (spawner != null) spawner.Return(ctx.capsule.gameObject);
                ctx.capsule = null;
            }

            if (ctx.capsuleHalf != null)
            {
                if (spawner != null) spawner.Return(ctx.capsuleHalf.gameObject);
                ctx.capsuleHalf = null;
            }
        }

        private MoverView ResolveFront(GroupViewContext ctx)
        {
            var leader = ctx.group?.Leader;
            return ctx.moverViews.FirstOrDefault(v => v != null && v.Mover == leader) ?? ctx.moverViews[0];
        }

        public void Unbind()
        {
            if (_groupId != -1 && ActiveContexts.TryGetValue(_groupId, out var ctx))
            {
                ctx.moverViews.Remove(_view);
                if (ctx.moverViews.Count == 0)
                {
                    ReturnCapsules(ctx, _spawner);
                    ActiveContexts.Remove(_groupId);
                }
            }
            _view.Display.enabled = true;

            _view = null;
            _groupId = -1;
        }
    }
}
