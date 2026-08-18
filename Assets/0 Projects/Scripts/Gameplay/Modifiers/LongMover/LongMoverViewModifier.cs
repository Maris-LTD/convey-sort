using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Pooling;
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
            public readonly List<MoverView> moverViews = new();
            public LongMoverGroup group;
        }

        private static readonly Dictionary<int, GroupViewContext> ActiveContexts = new();

        private const string CapsulePath = "Mechanics/LongMover";

        [Inject] private readonly ISpawner _spawner;

        private int _groupId = -1;
        private MoverView _view;

        // Static context survives scene/level boundaries; owner resets on level teardown.
        public static void ResetAll(ISpawner spawner)
        {
            foreach (var ctx in ActiveContexts.Values)
            {
                if (ctx.capsule != null)
                {
                    if (spawner != null) spawner.Return(ctx.capsule.gameObject);
                    ctx.capsule = null;
                }
                ctx.moverViews.Clear();
            }
            ActiveContexts.Clear();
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
            if (ctx.capsule != null || ctx.moverViews.Count < 2) return;

            var prefab = Resources.Load<GameObject>(CapsulePath);
            if (prefab == null) return; // Null-safe: art not authored yet -> balls still travel, just no connector.

            var pos = ctx.moverViews[0].transform.position;
            var go = _spawner != null
                ? _spawner.Spawn(prefab, pos, Quaternion.identity, null)
                : Instantiate(prefab, pos, Quaternion.identity);

            ctx.capsule = go.GetComponent<LongMoverView>();
            if (ctx.capsule != null)
            {
                var front = ResolveFront(ctx);
                var back = ctx.moverViews.FirstOrDefault(v => v != front) ?? ctx.moverViews[0];
                ctx.capsule.Bind(front, back);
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
                    if (ctx.capsule != null)
                    {
                        if (_spawner != null) _spawner.Return(ctx.capsule.gameObject);
                        ctx.capsule = null;
                    }
                    ActiveContexts.Remove(_groupId);
                }
            }
            _view.Display.enabled = true;

            _view = null;
            _groupId = -1;
        }
    }
}
