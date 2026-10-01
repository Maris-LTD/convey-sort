using System.Collections.Generic;
using Games.Core.Events;
using Games.Core.Services;
using UnityEngine;
using System.Linq;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using UnityEngine.EventSystems;
using Electron.Eject;
using MNV;

namespace BallSort.Gameplay
{
    public class HolderView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private MoverView moverViewPrefab;
        [SerializeField] private List<Transform> slots;
        [SerializeField] private Transform releasePivot;
        [SerializeField] private Transform receivePivot;
        [SerializeField] private Transform targetReleasePivot;
        [SerializeField] private List<Renderer> holderRenderers;
        [SerializeField] private ViewModifierBinder viewModifierBinder;
        [SerializeField] private HolderAnimator holderAnimator;
        [SerializeField] private MoverViewStack moverViewStack;
        [SerializeField] private BoxCollider2D  boxCollider2D;
        [SerializeField] private Transform receivePivot0;
        [SerializeField] private Transform receivePivot1;

        [SerializeField] private GameObject conveyor;
        
        public ColorConfigDb colorConfig;
        public Renderer BoxOut => holderRenderers[0];
        public Renderer BoxIn => holderRenderers[1];
        
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;
        
        private IGameplayRegistry _registry;

        private Holder _holder;
        public Holder Holder => _holder;
        public HolderAnimator HolderAnimator => holderAnimator;
        public Transform TargetReleasePivot => targetReleasePivot;
        public List<Renderer> HolderRenderers => holderRenderers;
        private MoverContainer _moverContainer;

        public Transform ReceivePivot0 => receivePivot0;
        public Transform ReceivePivot1 => receivePivot1;
        
        private List<Transform> _originalSlots;
        private List<Material> _originalMaterials;
        private Animator _originalAnimator;

        private void Awake()
        {
            _moverContainer = GetComponentInChildren<MoverContainer>();
            _originalSlots = new List<Transform>(slots);
            CaptureOriginalHitBox();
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
            else
            {
                _gameAudio.Play(SfxId.TapOutFail);
                // _haptic.Play(HapticType.Failure);
            }
        }

        public Transform ReleasePivot => releasePivot;
        public Transform ReceivePivot => receivePivot;
        public IGameplayRegistry Registry => _registry;
        public MoverView MoverViewPrefab => moverViewPrefab;

        public Transform GetSlot(int i)
        {
            return slots[i];
        }

        // Read-only capacity, used by the map authoring tools to bound the mover stack.
        public int SlotCount => slots?.Count ?? 0;

        public MoverView GetMoverView(int i) => moverViewStack.Get(i);

        public void OverrideSlots(List<Transform> newSlots)
        {
            // Capture the prefab slots the first time they are replaced. Awake (runtime) sets this too, but
            // the map tool overrides slots in edit mode where Awake never ran, so capture lazily here.
            _originalSlots ??= new List<Transform>(slots);
            slots = newSlots;
        }

        public void OverrideAnimator(Animator animator)
        {
            holderAnimator.OverrideAnimator(animator);
        }

        private Vector2 _originalSize;
        private Vector2 _originalOffset;
        private bool _hasOriginalHitBox;


        private void CaptureOriginalHitBox()
        {
            if (_hasOriginalHitBox || boxCollider2D == null) return;
            _originalSize = boxCollider2D.size;
            _originalOffset = boxCollider2D.offset;
            _hasOriginalHitBox = true;
        }

        public void OverrideHitBoxSize(Vector2 size, Vector2 offSet)
        {
            if (boxCollider2D == null) return;
            CaptureOriginalHitBox();
            boxCollider2D.size = size;
            boxCollider2D.offset = offSet;
        }

        public void ReverseHitBoxSize()
        {
            if (boxCollider2D == null || !_hasOriginalHitBox) return;
            boxCollider2D.size = _originalSize;
            boxCollider2D.offset  = _originalOffset;
        }

        public void RestoreAnimator()
        {
            holderAnimator.ResetAnimator();
        }

        public void RestoreOriginalSlots()
        {
            if (_originalSlots != null) slots = new List<Transform>(_originalSlots);
        }

        // Edit-time tint preview (e.g. SameColor): swap every holder renderer to one material, capturing the
        // prefab materials lazily so RestoreOriginalMaterials can revert when the modifier is cleared/switched.
        public void OverrideMaterials(Material material)
        {
            if (holderRenderers == null || material == null) return;
            _originalMaterials ??= holderRenderers.Select(r => r != null ? r.sharedMaterial : null).ToList();
            foreach (var r in holderRenderers)
            {
                if (r != null) r.sharedMaterial = material;
            }
        }

        // Mirrors SameColorViewHolderModifier: BoxOut (index 0) / BoxIn (index 1) get distinct materials.
        public void OverrideMaterials(Material outMaterial, Material inMaterial)
        {
            if (holderRenderers == null) return;
            _originalMaterials ??= holderRenderers.Select(r => r != null ? r.sharedMaterial : null).ToList();
            if (holderRenderers.Count > 0 && holderRenderers[0] != null && outMaterial != null)
                holderRenderers[0].sharedMaterial = outMaterial;
            // if (holderRenderers.Count > 1 && holderRenderers[1] != null && inMaterial != null)
            //     holderRenderers[1].sharedMaterial = inMaterial;
        }

        public void RestoreOriginalMaterials()
        {
            if (_originalMaterials == null || holderRenderers == null) return;
            for (int i = 0; i < holderRenderers.Count && i < _originalMaterials.Count; i++)
            {
                if (holderRenderers[i] != null) holderRenderers[i].sharedMaterial = _originalMaterials[i];
            }
            _originalMaterials = null;
        }

        public void SetMoverView(int index, MoverView moverView) => moverViewStack.Set(index, moverView);

        public void PlayPopIn(float startDelay) => moverViewStack.PlayPopIn(startDelay);

        // spawnMovers = false leaves the holder empty (level-transition visual: the real level pops its movers in).
        public void Bind(Holder holder, IBoardService boardService, IGameplayRegistry registry, bool spawnMovers = true)
        {
            _holder = holder;
            _registry = registry;
            
            if (_moverContainer != null)
            {
                _moverContainer.Initialize(boardService, registry);
            }

            moverViewStack.Initialize(this, _moverContainer, registry, holderAnimator);
            SubscribeHolder();

            var posData = holder.Data.position;
            transform.position = new Vector3(posData.x, posData.y, posData.z);
            transform.rotation = Quaternion.Euler(0, 0, holder.Data.rotation);

            // Bind view modifiers FIRST using the Hybrid pattern
            viewModifierBinder.Bind(this, holder.Modifiers);

            moverViewStack.Spawn(holder, spawnMovers);

            var pos = transform.position;
            var moveDir = boardService.GetMovementDirection(pos, holder.Data.linkedTrack);
            var targetReleasePos = pos;
            var releasePos = targetReleasePos - boardService.Segment * moveDir;
            var receivePos = pos - moveDir;
            
            releasePivot.position = releasePos;
            receivePivot.position = receivePos;
            targetReleasePivot.position = targetReleasePos;

            if (_moverContainer != null) _moverContainer.CacheReleaseSide();

            HolderLayers.Apply(gameObject, holder, conveyor);
            HolderAnimator.PlayIdle();
        }

        public void UnbindAndReturnToPool()
        {
            if (holderAnimator != null) holderAnimator.KillAll();

            if (_originalSlots != null)
            {
                slots = new List<Transform>(_originalSlots);
            }

            RestoreAnimator();
            ReverseHitBoxSize();
            
            viewModifierBinder.Unbind();

            if (_holder != null)
            {
                UnsubscribeHolder();
                _holder = null;
            }

            moverViewStack.ReturnAll();
        }

        private void SubscribeHolder()
        {
            _holder.OnMoverReleased += moverViewStack.OnReleased;
            _holder.OnMoverReceived += moverViewStack.OnReceived;
            _holder.OnMoverRemoved += moverViewStack.OnRemoved;
            _holder.OnMoverRepositionedRequested += moverViewStack.OnReposition;
            _holder.OnMoverCompactRequested += moverViewStack.OnCompact;
            _holder.OnLayerChanged += UpdateHolderLayer;
            _holder.OnCompleted += PlayCompletedAnimation;
        }

        private void UnsubscribeHolder()
        {
            _holder.OnMoverReleased -= moverViewStack.OnReleased;
            _holder.OnMoverReceived -= moverViewStack.OnReceived;
            _holder.OnMoverRemoved -= moverViewStack.OnRemoved;
            _holder.OnMoverRepositionedRequested -= moverViewStack.OnReposition;
            _holder.OnMoverCompactRequested -= moverViewStack.OnCompact;
            _holder.OnLayerChanged -= UpdateHolderLayer;
            _holder.OnCompleted -= PlayCompletedAnimation;
        }

        private void OnDestroy()
        {
            if (_holder != null)
            {
                UnsubscribeHolder();
            }
        }
        
        private void PlayCompletedAnimation()
        {
            if (holderAnimator != null) holderAnimator.PlayCompletedAnimation();
        }
        private void UpdateHolderLayer()
        {
            if (_holder == null) return;
            HolderLayers.Apply(gameObject, _holder, conveyor);
        }
    }
}