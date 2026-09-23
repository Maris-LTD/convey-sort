using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Modifiers;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HolderManager : MonoBehaviour, IHolderService
    {
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private HolderViewPool viewPool;
        [SerializeField] private SplineMoverRemover splineMoverRemover;
        // Holds the movers at scale 0 while the loading screen is still covering the board.
        [SerializeField] private float popInStartDelay = 1f;
        [SerializeField] private float popInHolderStagger = 0.05f;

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
        [Inject] private readonly ILongMoverManager _longMoverManager;
        [Inject] private readonly IChainedMoverManager _chainedMoverManager;
        [Inject] private readonly ILockManager _lockManager;

        private LevelData _levelData;
        private int _continueCount;
        private Holder _continueHolder;

        public IReadOnlyList<Holder> Holders => _holders;
        public int ContinueCount => _continueCount;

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

        public void SetUp(LevelData levelData, int levelIndex)
        {
            _colorReservationService.Reset();
            _frozenManager.Initialize();
            _longMoverManager.Initialize();
            _chainedMoverManager.Initialize();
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

            var startDelay = levelIndex <= GameConfigAdapter.QuickSpamLevel ? 0 : popInStartDelay;
            
            for (int i = 0; i < _views.Count; i++)
            {
                if (_views[i] != null) _views[i].PlayPopIn(startDelay + i * popInHolderStagger);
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

        // Lần 1: sinh continue holder (mode 4). Lần 2-3: grow 4->6->8. Lần 4+: không đụng holder (chỉ splines).
        public void ApplyContinue()
        {
            if (_levelData?.continueHolders == null || _levelData.continueHolders.Count == 0)
            {
                _continueCount++;
                return;
            }

            if (_continueCount == 0)
            {
                SpawnContinueHolder(_levelData.continueHolders[0]);
            }
            else if (_continueCount <= 2 && _continueHolder != null)
            {
                GrowContinueHolder(2);
            }

            _continueCount++;
            _splineMoverTracker?.PublishCountChanged();
        }

        private void SpawnContinueHolder(HolderData data)
        {
            _continueHolder = AddHolder(data, true);
            _continueHolder.StartLevel();

            var continueView = GetHolderView(_continueHolder)?.GetComponent<ContinueHolderView>();
            if (continueView != null) continueView.SetMode(_continueHolder.Movers.Count);

            _eventBus.Publish(new HolderSpawnedEvent { Holder = _continueHolder });
        }

        private void GrowContinueHolder(int slotCount)
        {
            _continueHolder.GrowSlots(slotCount);

            var continueView = GetHolderView(_continueHolder)?.GetComponent<ContinueHolderView>();
            if (continueView != null) continueView.SetMode(_continueHolder.Movers.Count);

            _continueHolder.RequestReposition();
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
            if (BallSort.Common.Command.CommandManager.Instance != null)
            {
                BallSort.Common.Command.CommandManager.Instance.Clear();
            }

            _continueCount = 0;
            _continueHolder = null;
            _levelData = null;

            if (splineMoverRemover != null) splineMoverRemover.KillAll();
            FrozenMoverViewModifier.ResetAll(_spawner);
            LongMoverViewModifier.ResetAll(_spawner);
            ChainedMoverViewModifier.ResetAll(_spawner);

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
                RefreshHolderLayers();
                return;
            }

            if (id == -2)
            {
                _holders.ForEach(x => x.IsHolderFocus = true);
                RefreshHolderLayers();
                return;
            }

            if (id < 0 || id >= _holders.Count)
                return;
            _holders.ForEach(x => x.IsHolderFocus = true);
            _holders[id].IsHolderFocus = false;
            RefreshHolderLayers();
        }

        private void RefreshHolderLayers()
        {
            _holders.ForEach(x => x.RaiseLayerChanged());
        }
    }
}