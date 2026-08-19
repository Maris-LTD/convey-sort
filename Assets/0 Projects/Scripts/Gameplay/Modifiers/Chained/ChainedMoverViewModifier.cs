using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Pooling;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{

    public class ChainedMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private class GroupViewContext
        {
            public ChainedView view;
            public ChainedGroup group;
            public Action<int> onLinkBroken;
            public Action<int> onSegmentBroken;
            public readonly List<MoverView> moverViews = new();
            public bool groupCovered;
        }

        private static readonly Dictionary<int, GroupViewContext> ActiveContexts = new();

        private const string ViewPath = "Mechanics/ChainedMover";

        [Inject] private readonly ISpawner _spawner;

        private int _groupId = -1;
        private MoverView _view;
        private MoverCoverController _cover;
        private bool _ownsGroupCover;

        // Static context sống qua ranh giới scene/level; owner reset lúc teardown level.
        public static void ResetAll(ISpawner spawner)
        {
            foreach (var context in ActiveContexts.Values)
            {
                Teardown(context, spawner);
            }
            ActiveContexts.Clear();
        }

        public void Bind(MoverView view, Mover model)
        {
            _view = view;

            var modifier = model.Modifiers.OfType<ChainedMoverModifier>().FirstOrDefault();
            if (modifier?.Group == null) return;

            _groupId = modifier.GroupId;

            if (!ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context = new GroupViewContext { group = modifier.Group };
                ActiveContexts[_groupId] = context;
            }

            if (!context.moverViews.Contains(view))
            {
                context.moverViews.Add(view);
            }

            TrySpawnView(context);

            _cover = new MoverCoverController();
            _cover.Bind(model);
            CheckGroupCover(context);
        }

        private void CheckGroupCover(GroupViewContext context)
        {
            if (_cover == null || !_cover.IsCovered || context == null || context.view == null) return;
            if (context.groupCovered) return;

            context.groupCovered = true;
            _ownsGroupCover = true;
            _cover.Register(context.view.gameObject);
        }

        private void ReleaseGroupCover()
        {
            if (!_ownsGroupCover) return;
            _ownsGroupCover = false;

            if (_groupId != -1 && ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context.groupCovered = false;
                if (context.view != null && _cover != null)
                {
                    _cover.Unregister(context.view.gameObject);
                }
            }
        }

        private void TrySpawnView(GroupViewContext context)
        {
            if (context.view != null || context.group == null) return;

         
            if (context.group.TotalMemberCount < ChainedGroup.MinChainedBallCount) return;

       
            if (context.moverViews.Count < context.group.TotalMemberCount) return;

            var prefab = Resources.Load<GameObject>(ViewPath);
            if (prefab == null) return; // Null-safe: chưa author art -> ball vẫn chạy, chỉ không có khung.

            var position = context.moverViews[0].transform.position;
            var go = _spawner != null
                ? _spawner.Spawn(prefab, position, Quaternion.identity, null)
                : Instantiate(prefab, position, Quaternion.identity);

            context.view = go.GetComponent<ChainedView>();
            if (context.view == null) return;

            context.view.Bind(BuildSegments(context));

            // Level có thể vào lại giữa chừng (view rebind sau khi đã đứt dây): áp lại trạng thái đã đứt (không phát animation lại).
            for (int order = 0; order < context.group.SegmentCount; order++)
            {
                if (!context.group.IsSegmentChained(order)) context.view.SetSegmentBroken(order, animate: false);
                if (order < context.group.SegmentCount - 1 && !context.group.IsLinkAlive(order))
                {
                    context.view.SetLinkBroken(order, animate: false);
                }
            }

            context.onLinkBroken = context.view.SetLinkBroken;
            context.onSegmentBroken = context.view.SetSegmentBroken;
            context.group.OnLinkBroken += context.onLinkBroken;
            context.group.OnSegmentBroken += context.onSegmentBroken;

            CheckGroupCover(context);
        }

        private static List<IReadOnlyList<MoverView>> BuildSegments(GroupViewContext context)
        {
            var segments = new List<IReadOnlyList<MoverView>>();

            for (int order = 0; order < context.group.SegmentCount; order++)
            {
                var members = context.group.Segment(order);
                var views = new List<MoverView>();

                if (members != null)
                {
                    foreach (var member in members)
                    {
                        var view = context.moverViews.FirstOrDefault(v => v != null && v.Mover == member);
                        if (view != null) views.Add(view);
                    }
                }

                segments.Add(views);
            }

            return segments;
        }

        public void Unbind()
        {
            ReleaseGroupCover();
            _cover?.Dispose();
            _cover = null;

            if (_groupId != -1 && ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context.moverViews.Remove(_view);
                if (context.moverViews.Count == 0)
                {
                    Teardown(context, _spawner);
                    ActiveContexts.Remove(_groupId);
                }
            }

            _view = null;
            _groupId = -1;
        }

        private static void Teardown(GroupViewContext context, ISpawner spawner)
        {
            context.groupCovered = false;

            if (context.group != null)
            {
                if (context.onLinkBroken != null) context.group.OnLinkBroken -= context.onLinkBroken;
                if (context.onSegmentBroken != null) context.group.OnSegmentBroken -= context.onSegmentBroken;
            }
            context.onLinkBroken = null;
            context.onSegmentBroken = null;

            if (context.view != null)
            {
                context.view.Clear();
                if (spawner != null) spawner.Return(context.view.gameObject);
                context.view = null;
            }

            context.moverViews.Clear();
        }
    }
}
