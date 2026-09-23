using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Pooling;
using BallSort.Global;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class FrozenMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private class GroupViewContext
        {
            public FrozenView frozenViewInstance;
            public List<MoverView> moverViews = new();
            public FrozenGroup frozenGroup;

            // The group view is shared, so only the first covered member owns its cover state.
            public bool groupCovered;
        }

        private static readonly Dictionary<int, GroupViewContext> ActiveContexts = new();

        private const string IcePath = "Mechanics/Ice";

        private int _groupId = -1;
        private MoverView _view;
        private FrozenGroup _frozenGroup;
        private GameObject _iceInstance;
        private GameObject _iceVfxPrefab;
        private MoverCoverController _cover;
        private bool _ownsGroupCover;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IVfxSpawnService _vfxSpawnService;
        [Inject] private readonly IGameAudio _gameAudio;

        // Static context survives scene/level boundaries; owner must reset on level teardown to avoid leaks + groupId collisions.
        public static void ResetAll(ISpawner spawner)
        {
            foreach (var context in ActiveContexts.Values)
            {
                if (context.frozenViewInstance != null)
                {
                    if (spawner != null) spawner.Return(context.frozenViewInstance.gameObject);
                    context.frozenViewInstance = null;
                }
                context.moverViews.Clear();
            }
            ActiveContexts.Clear();
        }

        public void Bind(MoverView view, Mover model)
        {
            _view = view;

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
                    var go = _spawner.Spawn(prefab, _view.transform.position, Quaternion.identity, null);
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
                _iceVfxPrefab = context.frozenViewInstance.IceVfxPrefab;
            }

            SpawnIce();

            _cover = new MoverCoverController();
            _cover.Bind(model);
            if (!_cover.IsCovered) return;

            _cover.Register(_iceInstance);

            if (!context.groupCovered && context.frozenViewInstance != null)
            {
                context.groupCovered = true;
                _ownsGroupCover = true;
                _cover.Register(context.frozenViewInstance.gameObject);
            }
        }

        private void ReleaseGroupCover()
        {
            if (!_ownsGroupCover) return;
            _ownsGroupCover = false;

            if (ActiveContexts.TryGetValue(_groupId, out var context))
            {
                context.groupCovered = false;
                if (context.frozenViewInstance != null)
                {
                    _cover?.Unregister(context.frozenViewInstance.gameObject);
                }
            }
        }

        private void SpawnIce()
        {
            if (_iceInstance != null || _spawner == null || _view == null) return;

            var icePrefab = Resources.Load<GameObject>(IcePath);
            if (icePrefab == null) return;

            _iceInstance = _spawner.Spawn(icePrefab, _view.transform.position, _view.transform.rotation, _view.transform);
            _iceInstance.transform.localScale = Vector3.one;
        }

        private void ReturnIce()
        {
            if (_iceInstance == null) return;
            _cover?.Unregister(_iceInstance);
            if (_spawner != null) _spawner.Return(_iceInstance);
            _iceInstance = null;
        }

        private void PlayMeltVfx()
        {
            if (_iceVfxPrefab == null || _view == null || _vfxSpawnService == null) return;
            _vfxSpawnService.Play(_iceVfxPrefab, _view.transform.position - Vector3.forward);
        }

        private void HandleFrozenMelted()
        {
            PlayMeltVfx();
            ReturnIce();
            
            _gameAudio.Play(SfxId.Frozen2);

            ReleaseGroupCover();

            if (ActiveContexts.TryGetValue(_groupId, out var context))
            {
                if (context.frozenViewInstance != null)
                {
                    _spawner.Return(context.frozenViewInstance.gameObject);
                    context.frozenViewInstance = null;
                }
            }
        }

        public void UpdateGroupView()
        {
            if (ActiveContexts.TryGetValue(_groupId, out var context) && context.frozenViewInstance != null)
            {
                context.frozenViewInstance.UpdateView();
            }
        }

        public void Unbind()
        {
            ReturnIce();
            ReleaseGroupCover();
            _cover?.Dispose();
            _cover = null;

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
            _groupId = -1;
        }
    }
}