using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VCGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public class FrozenMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private class GroupViewContext
        {
            public FrozenView frozenViewInstance;
            public List<MoverView> moverViews = new();
            public FrozenGroup frozenGroup;
        }

        private static readonly Dictionary<int, GroupViewContext> ActiveContexts = new();

        private int _groupId;
        private MoverView _view;
        private ISpawner _spawner;
        private FrozenGroup _frozenGroup;

        public void Bind(MoverView view, Mover model, ISpawner spawner)
        {
            _view = view;
            _spawner = spawner;

            var groupMod = model.Modifiers.OfType<FrozenMoverModifier>().FirstOrDefault();
            if (groupMod == null) return;

            _groupId = groupMod.GroupId;
            _frozenGroup = groupMod.FrozenGroup;

            if (_frozenGroup != null)
            {
                _frozenGroup.OnFrozenMelted += HandleFrozenMelted;
            }

            if (!ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context = new GroupViewContext { frozenGroup = _frozenGroup };
                ActiveContexts[_groupId] = context;
            }
            context.moverViews.Add(view);

            if (context.frozenViewInstance == null)
            {
                var prefab = Resources.Load<GameObject>("Mechanics/Frozen");
                if (prefab != null)
                {
                    // Spawn at the mover position initially
                    var go = _spawner.Spawn(prefab, _view.transform.position, Quaternion.identity, FrozenManager.Instance.transform);
                    context.frozenViewInstance = go.GetComponent<FrozenView>();
                    if (context.frozenViewInstance != null)
                    {
                        context.frozenViewInstance.Bind(_frozenGroup);
                    }
                }
            }

            if (context.frozenViewInstance != null)
            {
                context.frozenViewInstance.AddFrozenMover(view);
            }
        }

        private void HandleFrozenMelted()
        {
            if (ActiveContexts.TryGetValue(_groupId, out var context))
            {
                if (context.frozenViewInstance != null)
                {
                    _spawner.Return(context.frozenViewInstance.gameObject);
                    context.frozenViewInstance = null;
                }
            }
        }

        public void Unbind()
        {
            if (_frozenGroup != null)
            {
                _frozenGroup.OnFrozenMelted -= HandleFrozenMelted;
                _frozenGroup = null;
            }

            if (ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context.moverViews.Remove(_view);
                if (context.moverViews.Count == 0)
                {
                    if (context.frozenViewInstance != null)
                    {
                        _spawner.Return(context.frozenViewInstance.gameObject);
                        context.frozenViewInstance = null;
                    }
                    ActiveContexts.Remove(_groupId);
                }
                else if (context.frozenViewInstance != null)
                {
                    // Update positions/scale if one is removed (e.g. on cleanups)
                    context.frozenViewInstance.UpdateView();
                }
            }

            _view = null;
            _spawner = null;
        }
    }
}