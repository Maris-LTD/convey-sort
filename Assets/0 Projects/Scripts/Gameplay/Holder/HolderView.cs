using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using System.Linq;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Modifiers;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BallSort.Utils;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class HolderView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private MoverView moverViewPrefab;
        [SerializeField] private List<Transform> slots;
        [SerializeField] private Transform releasePivot;
        [SerializeField] private Transform receivePivot;
        [SerializeField] private List<Renderer> holderRenderers;

        public ColorConfigDb colorConfig;

        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly ISpawner _spawner;

        private IBoardService _boardService;
        private IHolderService _holderService;
        private IGameplayRegistry _registry;

        private List<MoverView> _movers = new();
        private Holder _holder;
        public Holder Holder => _holder;
        public List<Renderer> HolderRenderers => holderRenderers;
        private MoverContainer _moverContainer;

        private readonly List<IHolderViewModifier> _viewModifiers = new();
        private readonly List<Component> _dynamicComponents = new();
        private List<Transform> _originalSlots;

        private void Awake()
        {
            _moverContainer = GetComponentInChildren<MoverContainer>();
            _originalSlots = new List<Transform>(slots);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_holder == null) return;

            _eventBus.Publish(new HolderPointerDownEvent { Holder = _holder });

            var firstClickableMover = _holder.Movers.FirstOrDefault(m => m is { CanClick: true });
            if (firstClickableMover != null)
            {
                firstClickableMover.HandleMoverClicked();
            }
        }

        public Transform ReleasePivot => releasePivot;
        public Transform ReceivePivot => receivePivot;
        public IBoardService BoardService => _boardService;
        public IGameplayRegistry Registry => _registry;
        public IHolderService HolderService => _holderService;
        public MoverView MoverViewPrefab => moverViewPrefab;

        public Transform GetSlot(int i)
        {
            return slots[i];
        }

        // Read-only capacity, used by the map authoring tools to bound the mover stack.
        public int SlotCount => slots?.Count ?? 0;

        public MoverView GetMoverView(int i)
        {
            if (i >= 0 && i < _movers.Count)
            {
                return _movers[i];
            }

            return null;
        }

        public void OverrideSlots(List<Transform> newSlots)
        {
            // Capture the prefab slots the first time they are replaced. Awake (runtime) sets this too, but
            // the map tool overrides slots in edit mode where Awake never ran, so capture lazily here.
            _originalSlots ??= new List<Transform>(slots);
            slots = newSlots;
        }

        public void RestoreOriginalSlots()
        {
            if (_originalSlots != null) slots = new List<Transform>(_originalSlots);
        }

        public void SetMoverView(int index, MoverView moverView)
        {
            if (index >= 0 && index < _movers.Count)
            {
                _movers[index] = moverView;
            }
        }

        public void Bind(Holder holder, IBoardService boardService, IHolderService holderService,
            IGameplayRegistry registry)
        {
            _holder = holder;
            _boardService = boardService;
            _holderService = holderService;
            _registry = registry;
            
            if (_moverContainer != null)
            {
                _moverContainer.Initialize(boardService, registry);
            }

            _holder.OnMoverReleased += HandleMoverReleased;
            _holder.OnMoverReceived += HandleMoverReceived;
            _holder.OnMoverRemoved += HandleMoverRemoved;
            _holder.OnMoverRepositionedRequested += HandleMoverRepositionedRequested;
            _holder.onLayerChanged += UpdateHolderLayer;

            var posData = holder.Data.position;
            transform.position = new Vector3(posData.x, posData.y, posData.z);
            transform.rotation = Quaternion.Euler(0, 0, holder.Data.rotation);

            // Bind view modifiers FIRST using the Hybrid pattern
            foreach (var modelMod in holder.Modifiers)
            {
                var viewModType = ViewModifierMapping.GetViewModifierType(modelMod.GetType());
                if (viewModType == null) continue;

                if (GetComponent(viewModType) is not IHolderViewModifier viewMod)
                {
                    var comp = gameObject.AddComponent(viewModType);
                    _dynamicComponents.Add(comp);
                    viewMod = comp as IHolderViewModifier;
                }

                if (viewMod != null)
                {
                    viewMod.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   Bind(this, modelMod);
                    _viewModifiers.Add(viewMod);
                }
            }

            // Now instantiate mover views, limiting to slots.Count
            int moversToSpawn = Mathf.Min(holder.Movers.Count, slots.Count);
            for (int i = 0; i < moversToSpawn; i++)
            {
                var mover = holder.Movers[i];
                if (mover == null)
                {
                    _movers.Add(null);
                    continue;
                }

                var moverView = GetMoverViewInstance(i);
                moverView.Bind(mover, _boardService, _holderService, _registry);
                _movers.Add(moverView);
            }

            // Pad remaining slots with null to keep _movers list size matching slots list size
            for (int i = moversToSpawn; i < slots.Count; i++)
            {
                _movers.Add(null);
            }

            var pos = receivePivot.position;
            pos -= boardService.Segment * boardService.GetMovementDirection(pos, holder.Data.linkedTrack);

            releasePivot.position = pos;

            string holderLayer = GetHolderLayer(holder);
            int layerId = LayerMask.NameToLayer(holderLayer);
            if (layerId != -1)
            {
                SetLayerRecursively(gameObject, layerId);
            }
        }

        public void UnbindAndReturnToPool()
        {
            if (_originalSlots != null)
            {
                slots = new List<Transform>(_originalSlots);
            }

            foreach (var viewMod in _viewModifiers)
            {
                viewMod.Unbind();
            }

            _viewModifiers.Clear();

            foreach (var comp in _dynamicComponents)
            {
                if (comp != null)
                {
                    Destroy(comp);
                }
            }

            _dynamicComponents.Clear();

            if (_holder != null)
            {
                _holder.OnMoverReleased -= HandleMoverReleased;
                _holder.OnMoverReceived -= HandleMoverReceived;
                _holder.OnMoverRemoved -= HandleMoverRemoved;
                _holder = null;
            }

            foreach (var moverView in _movers)
            {
                if (moverView != null)
                {
                    moverView.Unbind(_registry);
                    if (_spawner != null)
                    {
                        _spawner.Return(moverView.gameObject);
                    }
                }
            }

            _movers.Clear();
        }

        private void HandleMoverReleased(int index, float delay)
        {
            if (index >= 0 && index < _movers.Count)
            {
                var moverView = _movers[index];
                if (moverView != null)
                {
                    int inSplinesLayer = LayerMask.NameToLayer("InSplines");
                    if (inSplinesLayer != -1)
                    {
                        moverView.SetLayerRecursively(inSplinesLayer);
                    }

                    if (_moverContainer != null)
                    {
                        _moverContainer.ReleaseMover(index, moverView, delay);
                    }
                    else
                    {
                        moverView.movement.StartMoving();
                    }

                    _movers[index] = null;
                }
            }
        }

        private void HandleMoverReceived(int index, Mover mover)
        {
            if (_registry == null) return;
            var moverView = _registry.GetMoverView(mover);
            if (moverView != null)
            {
                if (index >= 0 && index < _movers.Count)
                {
                    _movers[index] = moverView;
                    moverView.transform.SetParent(GetSlot(index));
                    moverView.transform.rotation = Quaternion.Euler(0, 0, 0);
                    if (_moverContainer != null)
                    {
                        _moverContainer.ReceiveMover(index, moverView);
                    }
                    else
                    {
                        moverView.movement.StopMoving();
                        string holderLayer = GetHolderLayer(_holder);
                        int layerId = LayerMask.NameToLayer(holderLayer);
                        if (layerId != -1)
                        {
                            moverView.SetLayerRecursively(layerId);
                        }
                    }
                }
            }
        }

        private void HandleMoverRemoved(int index, Mover mover)
        {
            if (index >= 0 && index < _movers.Count)
            {
                var moverView = _movers[index];
                if (moverView != null)
                {
                    Vector3 collectionPivot = Vector3.zero;
                    Camera mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        collectionPivot = mainCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 10f));
                        collectionPivot.z = moverView.transform.position.z;
                    }

                    Vector3 offset = new Vector3(
                        Random.Range(-0.4f, 0.4f),
                        Random.Range(-0.4f, 0.4f),
                        0f
                    );
                    Vector3 endValue = collectionPivot + offset;

                    float delay = index * 0.08f + Random.Range(0f, 0.05f);

                    var seq = DOTween.Sequence();
                    seq.SetDelay(delay);

                    seq.Append(moverView.transform.DOJumpCustom(endValue, -Vector3.forward, 3f, 1, 0.8f));

                    seq.OnComplete(() =>
                    {
                        moverView.Unbind(_registry);
                        if (_spawner != null)
                        {
                            _spawner.Return(moverView.gameObject);
                        }
                    });

                    _movers[index] = null;
                }
            }
        }

        private void HandleMoverRepositionedRequested(System.Action onComplete)
        {
            int tweenCount = 0;
            int totalTweens = 0;

            for (int i = 0; i < _holder.Movers.Count; i++)
            {
                var mover = _holder.Movers[i];
                if (mover == null) continue;

                var moverView = _registry.GetMoverView(mover);
                if (moverView == null) continue;

                totalTweens++;
            }

            // Update _movers list to match new order
            _movers.Clear();
            for (int i = 0; i < _holder.Movers.Count; i++)
            {
                var mover = _holder.Movers[i];
                if (mover == null)
                {
                    _movers.Add(null);
                    continue;
                }

                var moverView = _registry.GetMoverView(mover);
                _movers.Add(moverView);
            }

            if (totalTweens == 0)
            {
                onComplete?.Invoke();
                return;
            }

            // Animate movers to their new positions
            for (int i = 0; i < _holder.Movers.Count; i++)
            {
                var mover = _holder.Movers[i];
                if (mover == null) continue;

                var moverView = _registry.GetMoverView(mover);
                if (moverView == null) continue;

                var pivot = GetSlot(i);

                Vector3 oldWorldPos = moverView.transform.position;

                moverView.transform.SetParent(pivot);
                moverView.transform.rotation = Quaternion.Euler(0, 0, 0);
                moverView.transform.SetAsFirstSibling();

                Vector3 offset = oldWorldPos - pivot.position;
                moverView.transform.localPosition = offset;

                moverView.transform.DOLocalMove(Vector3.zero, 0.5f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        tweenCount++;
                        if (tweenCount == totalTweens)
                        {
                            onComplete?.Invoke();
                            _eventBus.Publish<HolderReleaseCompletedEvent>(new()
                            {
                                Holder = _holder
                            });
                        }
                    });
            }
        }

        private void OnDestroy()
        {
            if (_holder != null)
            {
                _holder.OnMoverReleased -= HandleMoverReleased;
                _holder.OnMoverReceived -= HandleMoverReceived;
                _holder.OnMoverRemoved -= HandleMoverRemoved;
            }
        }

        private MoverView GetMoverViewInstance(int index)
        {
            Transform slot = GetSlot(index);
            if (_spawner != null)
            {
                var go = _spawner.Spawn(moverViewPrefab.gameObject, slot.position, slot.rotation, slot);
                return go.GetComponent<MoverView>();
            }
            else
            {
                return Instantiate(moverViewPrefab, slot.position, slot.rotation, slot);
            }
        }

        public void UpdateHolderLayer()
        {
            if (_holder == null) return;

            string holderLayer = GetHolderLayer(_holder);
            int layerId = LayerMask.NameToLayer(holderLayer);
            if (layerId != -1)
            {
                SetLayerRecursively(gameObject, layerId);
            }
        }

        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            obj.layer = newLayer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }

        private string GetHolderLayer(Holder holder)
        {
            string layer = "InHolder";
            foreach (var mod in holder.Modifiers)
            {
                layer = mod.GetHolderLayer(layer);
            }

            return layer;
        }
    }
}