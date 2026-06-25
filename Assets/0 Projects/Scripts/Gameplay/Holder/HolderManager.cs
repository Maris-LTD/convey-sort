using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Modifiers;
using DG.Tweening;
using Electron.Eject;
using UnityEngine;
using BallSort.Utils;
using Random = UnityEngine.Random;

namespace BallSort.Gameplay
{
    public class HolderManager : MonoBehaviour, IHolderService
    {
        [SerializeField] private HolderView holderPrefab;
        [SerializeField] private LightView lightViewPrefab;
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private HolderView continueHolderPrefab;

        private readonly List<Holder> _holders = new();
        private readonly List<HolderView> _views = new();
        private LightView _lightViewInstance;

        private IBoardService _boardService;
        private IGameplayRegistry _registry;
        private IHolderFactory _holderFactory;
        private SplineMoverTracker _splineMoverTracker;
        private MoverReleaseBatcher _moverReleaseBatcher;
        private readonly List<Sequence> _removeSequences = new();

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IColorReservationService _colorReservationService;
        [Inject] private readonly IFrozenManager _frozenManager;
        [Inject] private readonly ILockManager _lockManager;

        private LevelData _levelData;
        private int _spawnedContinueHoldersCount;

        public List<Holder> Holders => _holders;

        public int MaxMoversOnSplines => _splineMoverTracker?.MaxMoversOnSplines ?? 0;
        public int TotalMoversCount => _splineMoverTracker?.TotalMoversCount ?? 0;

        private IDisposable _disposable;

        private void OnDestroy()
        {
            ClearAndDisposeHolders();
            _disposable?.Dispose();
        }

        public void Initialize(IBoardService boardService, IGameplayRegistry registry, IGameStatusService statusService)
        {
            _boardService = boardService;
            _registry = registry;
            _holderFactory = new HolderFactory(statusService);

            _disposable = _eventBus.SubscribeAsDisposable<HolderFocusEvent>(OnHolderFocus);
        }

        public void SetUp(LevelData levelData)
        {
            _colorReservationService.Reset();
            _frozenManager.Initialize();
            _lockManager.Initialize();
            ClearAndDisposeHolders();
            _views.Clear();

            if (levelData == null) return;

            _levelData = levelData;

            _splineMoverTracker = new SplineMoverTracker(() => _holders, levelData.lightData.number);
            _moverReleaseBatcher = new MoverReleaseBatcher(this, this, _registry);

            if (lightViewPrefab != null && levelData.lightData != null)
            {
                if (_spawner != null)
                {
                    var pos = new Vector3(levelData.lightData.position.x, levelData.lightData.position.y,
                        levelData.lightData.position.z);
                    var go = _spawner.Spawn(lightViewPrefab.gameObject, pos, Quaternion.identity, transform);
                    _lightViewInstance = go.GetComponent<LightView>();
                }
                else
                {
                    var pos = new Vector3(levelData.lightData.position.x, levelData.lightData.position.y,
                        levelData.lightData.position.z);
                    _lightViewInstance = Instantiate(lightViewPrefab, pos, Quaternion.identity, transform);
                }
            }

            foreach (var data in levelData.holders)
            {
                var holder = GetHolder(data);
                _holders.Add(holder);

                holder.getAllowedReleaseCount = () => MaxMoversOnSplines - GetActiveMoversOnSplinesCount();

                _splineMoverTracker.AddMovers(holder.Movers);

                var view = GetHolderView();
                view.Bind(holder, _boardService, this, _registry);
                _views.Add(view);
            }

            foreach (var holder in _holders)
            {
                holder.StartLevel();
            }

            _eventBus.Publish(new LevelSetUpEvent());
            _splineMoverTracker.PublishCountChanged();
        }

        public void SpawnContinueHolders()
        {
            if (_levelData == null || _levelData.continueHolders == null) return;

            int nextIndex = _spawnedContinueHoldersCount;
            if (nextIndex >= _levelData.continueHolders.Count) return;

            var data = _levelData.continueHolders[nextIndex];
            var holder = GetHolder(data);
            holder.IsContinue = true;
            _holders.Add(holder);

            holder.getAllowedReleaseCount = () => MaxMoversOnSplines - GetActiveMoversOnSplinesCount();

            _splineMoverTracker.AddMovers(holder.Movers);

            var view = GetHolderView(true);
            view.Bind(holder, _boardService, this, _registry);
            _views.Add(view);

            holder.StartLevel();

            // Publish the event that a new holder is spawned
            _eventBus.Publish(new HolderSpawnedEvent { Holder = holder });

            _spawnedContinueHoldersCount++;

            _splineMoverTracker.PublishCountChanged();
        }

        private Holder GetHolder(HolderData data)
        {
            return _holderFactory.CreateHolder(data, movementData);
        }

        private HolderView GetHolderView(bool isContinue = false)
        {
            var prefab = (isContinue && continueHolderPrefab != null) ? continueHolderPrefab : holderPrefab;

            if (_spawner != null)
            {
                var go = _spawner.Spawn(prefab.gameObject, transform.position, transform.rotation, transform);
                return go.GetComponent<HolderView>();
            }

            return Instantiate(prefab, transform);
        }

        public int GetActiveMoversOnSplinesCount()
        {
            return _splineMoverTracker?.ActiveMoversOnSplinesCount ?? 0;
        }

        public List<Mover> GetMoversOnSplines()
        {
            return _splineMoverTracker != null ? _splineMoverTracker.GetMoversOnSplines() : new List<Mover>();
        }

        public bool RemoveMoversOnSplinesByColor(int colorId)
        {
            if (_splineMoverTracker == null) return false;

            bool removedAny = false;
            foreach (var mover in _splineMoverTracker.GetMoversOnSplines())
            {
                if (mover == null || mover.TrueColorId != colorId) continue;

                var moverView = _registry != null ? _registry.GetMoverView(mover) : null;

                _splineMoverTracker.RemoveOnSplineMover(mover);

                if (moverView != null)
                {
                    AnimateRemoveSplineMover(moverView);
                }

                mover.Dispose();
                removedAny = true;
            }

            return removedAny;
        }

        private void AnimateRemoveSplineMover(MoverView moverView)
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

        private void ClearAndDisposeHolders()
        {
            _spawnedContinueHoldersCount = 0;
            _levelData = null;

            for (int i = _removeSequences.Count - 1; i >= 0; i--)
            {
                _removeSequences[i]?.Kill();
            }
            _removeSequences.Clear();

            FrozenMoverViewModifier.ResetAll(_spawner);

            if (_splineMoverTracker != null)
            {
                _splineMoverTracker.Dispose();
                _splineMoverTracker = null;
            }
            if (_moverReleaseBatcher != null)
            {
                _moverReleaseBatcher.Dispose();
                _moverReleaseBatcher = null;
            }

            if (_lightViewInstance != null)
            {
                if (_spawner != null)
                {
                    _spawner.Return(_lightViewInstance.gameObject);
                }
                else
                {
                    Destroy(_lightViewInstance.gameObject);
                }

                _lightViewInstance = null;
            }

            foreach (var holder in _holders)
            {
                holder.getAllowedReleaseCount = null;
                holder.Dispose();
            }

            _holders.Clear();

            foreach (var view in _views)
            {
                if (view != null)
                {
                    view.UnbindAndReturnToPool();
                    if (_spawner != null)
                    {
                        _spawner.Return(view.gameObject);
                    }
                }
            }

            _views.Clear();

            if (_registry != null && _spawner != null)
            {
                var remainingMoverViews = _registry.GetAllMoverViews();
                foreach (var moverView in remainingMoverViews)
                {
                    if (moverView != null)
                    {
                        moverView.Unbind(_registry);
                        _spawner.Return(moverView.gameObject);
                    }
                }

                _registry.Clear();
            }
        }

        public Transform GetHolderPivot(Holder holder)
        {
            foreach (var view in _views)
            {
                if (view != null && view.Holder == holder)
                {
                    return view.ReceivePivot;
                }
            }

            return null;
        }

        public HolderView GetHolderView(Holder holder)
        {
            foreach (var view in _views)
            {
                if (view != null && view.Holder == holder)
                {
                    return view;
                }
            }

            return null;
        }

        public int GetReleasingHoldersCount()
        {
            int count = 0;
            foreach (var holder in _holders)
            {
                if (holder.IsReleasing)
                {
                    count++;
                }
            }
            return count;
        }

        private void OnHolderFocus(HolderFocusEvent holderFocusEvent)
        {
            var id = holderFocusEvent.holderId;

            if (id == -1)
            {
                _holders.ForEach(x => x.IsHolderFocus = false);
                return;
            }
            
            if (id < 0 || id >= _holders.Count)
                return;
            _holders.ForEach(x => x.IsHolderFocus = true);
            _holders[id].IsHolderFocus = false;
        }
    }
}