using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Modifiers;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HolderManager : MonoBehaviour, IHolderService
    {
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private HolderViewPool viewPool;
        [SerializeField] private SplineMoverRemover splineMoverRemover;

        private readonly List<Holder> _holders = new();
        private readonly List<HolderView> _views = new();

        private IBoardService _boardService;
        private IGameplayRegistry _registry;
        private IHolderFactory _holderFactory;
        private SplineMoverTracker _splineMoverTracker;
        private MoverReleaseBatcher _moverReleaseBatcher;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IColorReservationService _colorReservationService;
        [Inject] private readonly IFrozenManager _frozenManager;
        [Inject] private readonly ILockManager _lockManager;

        private LevelData _levelData;
        private int _spawnedContinueHoldersCount;

        public IReadOnlyList<Holder> Holders => _holders;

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
            splineMoverRemover.Initialize(registry);

            _disposable = _eventBus.SubscribeAsDisposable<HolderFocusEvent>(OnHolderFocus);
        }

        public void SetUp(LevelData levelData)
        {
            _colorReservationService.Reset();
            _frozenManager.Initialize();
            _lockManager.Initialize();
            ClearAndDisposeHolders();

            if (levelData == null) return;

            _levelData = levelData;

            _splineMoverTracker = new SplineMoverTracker(() => _holders, levelData.lightData.number);
            _moverReleaseBatcher = new MoverReleaseBatcher(this, _registry);

            viewPool.SpawnLight(levelData);

            foreach (var data in levelData.holders)
            {
                AddHolder(data, false);
            }

            foreach (var holder in _holders)
            {
                holder.StartLevel();
            }

            _eventBus.Publish(new LevelSetUpEvent());
            _splineMoverTracker.PublishCountChanged();
        }

        private Holder AddHolder(HolderData data, bool isContinue)
        {
            var holder = _holderFactory.CreateHolder(data, movementData);
            holder.IsContinue = isContinue;
            _holders.Add(holder);

            holder.SetAllowedReleaseCountProvider(() => MaxMoversOnSplines - GetActiveMoversOnSplinesCount());
            _splineMoverTracker.AddMovers(holder.Movers);

            var view = viewPool.GetView(isContinue);
            view.Bind(holder, _boardService, _registry);
            _views.Add(view);

            return holder;
        }

        public bool SpawnContinueHolders()
        {
            if (_levelData == null || _levelData.continueHolders == null) return false;

            int nextIndex = _spawnedContinueHoldersCount;
            if (nextIndex >= _levelData.continueHolders.Count) return false;

            var holder = AddHolder(_levelData.continueHolders[nextIndex], true);
            holder.StartLevel();

            // Publish the event that a new holder is spawned
            _eventBus.Publish(new HolderSpawnedEvent { Holder = holder });

            _spawnedContinueHoldersCount++;

            _splineMoverTracker.PublishCountChanged();
            return true;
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
            return splineMoverRemover.RemoveByColor(_splineMoverTracker, colorId);
        }

        private void ClearAndDisposeHolders()
        {
            _spawnedContinueHoldersCount = 0;
            _levelData = null;

            if (splineMoverRemover != null) splineMoverRemover.KillAll();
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

            if (viewPool != null) viewPool.ReturnLight();

            foreach (var holder in _holders)
            {
                holder.SetAllowedReleaseCountProvider(null);
                holder.Dispose();
            }

            _holders.Clear();

            foreach (var view in _views)
            {
                if (viewPool != null) viewPool.ReturnView(view);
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

            if (id == -2)
            {
                _holders.ForEach(x => x.IsHolderFocus = true);
                return;
            }

            if (id < 0 || id >= _holders.Count)
                return;
            _holders.ForEach(x => x.IsHolderFocus = true);
            _holders[id].IsHolderFocus = false;
        }
    }
}