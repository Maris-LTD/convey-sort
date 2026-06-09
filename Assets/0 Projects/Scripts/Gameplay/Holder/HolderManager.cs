using System;
using System.Collections.Generic;
using UnityEngine;
using VcGame.GameData;
using VcGame.Common.Pooling;
using VcGame.Common.Command;
using VcGame.Gameplay.Board;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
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
        private ISpawner _spawner;
        private IGameStatusService _statusService;

        private LevelData _levelData;
        private int _spawnedContinueHoldersCount;

        public List<Holder> Holders => _holders;

        private readonly List<IDisposable> _subscriptions = new();

        private readonly List<ReleaseInfo> _pendingReleases = new();
        private Holder _pendingReleaseHolder;
        private bool _releaseBatchScheduled;

        private void Start()
        {
            _subscriptions.Add(
                GameplayEventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(HandleMoverReleasedEvent));
            _subscriptions.Add(
                GameplayEventBus.SubscribeAsDisposable<MoverArrivedInHolderEvent>(HandleMoverReceivedEvent));
            _subscriptions.Add(GameplayEventBus.SubscribeAsDisposable<MaxSlotChangedEvent>(HandleMaxSlotCountChanged));
            _subscriptions.Add(
                GameplayEventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(HandleMoverRemovedFromGameEvent));
        }

        private void OnDestroy()
        {
            foreach (var sub in _subscriptions) sub.Dispose();
            _subscriptions.Clear();
            ClearAndDisposeHolders();
        }

        private int _totalMoversCount;
        private int _activeMoversOnSplinesCount;

        public int MaxMoversOnSplines { get; private set; }
        public int TotalMoversCount => _totalMoversCount;

        private readonly List<Mover> _allMovers = new();

        public void Initialize(IBoardService boardService, IGameplayRegistry registry, ISpawner spawner,
            IGameStatusService statusService)
        {
            _boardService = boardService;
            _registry = registry;
            _spawner = spawner;
            _statusService = statusService;
        }

        public void SetUp(LevelData levelData)
        {
            FrozenManager.Instance.Initialize();
            LockManager.Instance.Initialize();
            ClearAndDisposeHolders();
            _views.Clear();
            _allMovers.Clear();
            _totalMoversCount = 0;
            _activeMoversOnSplinesCount = 0;

            if (levelData == null) return;

            _levelData = levelData;

            MaxMoversOnSplines = levelData.lightData.number;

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

                holder.GetAllowedReleaseCount = () => MaxMoversOnSplines - GetActiveMoversOnSplinesCount();

                foreach (var mover in holder.Movers)
                {
                    if (mover != null)
                    {
                        _allMovers.Add(mover);
                        _totalMoversCount++;
                    }
                }

                var view = GetHolderView();
                view.Bind(holder, _boardService, this, _registry, _spawner);
                _views.Add(view);
            }

            foreach (var holder in _holders)
            {
                holder.StartLevel();
            }

            GameplayEventBus.Publish(new LevelSetUpEvent());
            GameplayEventBus.Publish(new MoversCountChangedEvent
                { ActiveCount = GetActiveMoversOnSplinesCount(), MaxCount = MaxMoversOnSplines });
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

            holder.GetAllowedReleaseCount = () => MaxMoversOnSplines - GetActiveMoversOnSplinesCount();

            foreach (var mover in holder.Movers)
            {
                if (mover != null)
                {
                    _allMovers.Add(mover);
                    _totalMoversCount++;
                }
            }

            var view = GetHolderView(true);
            view.Bind(holder, _boardService, this, _registry, _spawner);
            _views.Add(view);

            holder.StartLevel();

            // Publish the event that a new holder is spawned
            GameplayEventBus.Publish(new HolderSpawnedEvent { Holder = holder });

            _spawnedContinueHoldersCount++;

            GameplayEventBus.Publish(new MoversCountChangedEvent
                { ActiveCount = GetActiveMoversOnSplinesCount(), MaxCount = MaxMoversOnSplines });
        }

        private Holder GetHolder(HolderData data)
        {
            return new Holder(data, movementData, _statusService);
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
            return _activeMoversOnSplinesCount;
        }

        public List<Mover> GetMoversOnSplines()
        {
            List<Mover> onSplines = new List<Mover>();
            foreach (var mover in _allMovers)
            {
                if (!IsMoverInAnyHolder(mover))
                {
                    onSplines.Add(mover);
                }
            }

            return onSplines;
        }

        private bool IsMoverInAnyHolder(Mover mover)
        {
            foreach (var holder in _holders)
            {
                if (holder.Movers.Contains(mover))
                {
                    return true;
                }
            }

            return false;
        }

        private void ClearAndDisposeHolders()
        {
            _spawnedContinueHoldersCount = 0;
            _levelData = null;
            _activeMoversOnSplinesCount = 0;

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
                holder.GetAllowedReleaseCount = null;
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

        private void HandleMoverReleasedEvent(MoverReleasedFromHolderEvent evt)
        {
            if (_holders.Contains(evt.Holder))
            {
                _activeMoversOnSplinesCount++;
                GameplayEventBus.Publish(new MoversCountChangedEvent
                    { ActiveCount = _activeMoversOnSplinesCount, MaxCount = MaxMoversOnSplines });
            }

            // Batch releases
            _pendingReleaseHolder = evt.Holder;
            _pendingReleases.Add(new ReleaseInfo(evt.Mover, evt.SlotIndex));

            if (!_releaseBatchScheduled)
            {
                _releaseBatchScheduled = true;
                StartCoroutine(CoProcessReleaseBatch());
            }
        }

        private System.Collections.IEnumerator CoProcessReleaseBatch()
        {
            yield return new WaitForEndOfFrame();

            if (CommandManager.Instance != null && _pendingReleaseHolder != null && _pendingReleases.Count > 0)
            {
                var command = new ReleaseMoverCommand(_pendingReleaseHolder, new List<ReleaseInfo>(_pendingReleases),
                    this, _registry);
                CommandManager.Instance.ExecuteCommand(command);
            }

            _pendingReleases.Clear();
            _pendingReleaseHolder = null;
            _releaseBatchScheduled = false;
        }

        private void HandleMoverReceivedEvent(MoverArrivedInHolderEvent evt)
        {
            if (_holders.Contains(evt.Holder))
            {
                _activeMoversOnSplinesCount--;
                GameplayEventBus.Publish(new MoversCountChangedEvent
                    { ActiveCount = _activeMoversOnSplinesCount, MaxCount = MaxMoversOnSplines });
            }
        }

        private void HandleMoverRemovedFromGameEvent(MoverRemovedFromGameEvent evt)
        {
            if (_allMovers.Remove(evt.Mover))
            {
                _totalMoversCount--;
            }
        }

        private void HandleMaxSlotCountChanged(MaxSlotChangedEvent evt)
        {
            MaxMoversOnSplines = evt.NewMaxCount;
            GameplayEventBus.Publish(new MoversCountChangedEvent
                { ActiveCount = _activeMoversOnSplinesCount, MaxCount = MaxMoversOnSplines });
        }

        #region Testing

        [ContextMenu("Test Shuffle")]
        public void TestSwap()
        {
            _holders[0].ShuffleMoversByRow();
        }

        #endregion
    }
}