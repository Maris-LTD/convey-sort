using System;
using System.Linq;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using DG.Tweening;

namespace BallSort.Gameplay
{
    public class LockMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private const string KeyViewPath = "Mechanics/Key";

        [Inject] private readonly ILockManager _lockManager;
        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;

        private MoverView _view;
        private Mover _model;
        private KeyView _keyInstance;
        private IDisposable _releaseSub;
        private IDisposable _removedSub;
        private IDisposable _holderCompletedSub;
        private int _colorId;
        private bool _isFlying;
        private MoverCoverController _cover;

        [Header("Key Fly Animation")]
        [SerializeField] private float approachDistance = 1f;
        [SerializeField] private float approachDuration = 0.4f;
        [SerializeField] private float insertDuration = 0.2f;
        [SerializeField] private float rotateDuration = 0.2f;
        [SerializeField] private float insertRotateY = 90f;
        [SerializeField] private float flyScalePeak = 1.3f;

        public void Bind(MoverView view, Mover model)
        {
            _view = view;
            _model = model;
            _isFlying = false;

            var keyMod = _model.Modifiers.OfType<LockMoverModifier>().FirstOrDefault();
            if (keyMod == null) return;

            _colorId = keyMod.LockColorId;

            _releaseSub = _eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(OnMoverReleasedEvent);
            _removedSub = _eventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(OnMoverRemovedEvent);
            _holderCompletedSub = _eventBus.SubscribeAsDisposable<HolderCompletedEvent>(OnHolderCompletedEvent);

            var prefab = Resources.Load<GameObject>(KeyViewPath);
            if (prefab != null && _spawner != null)
            {
                var go = _spawner.Spawn(prefab, _view.transform.position - view.transform.forward, _view.transform.rotation, _view.transform);
                _keyInstance = go.GetComponent<KeyView>();
                if (_keyInstance != null)
                {
                    _keyInstance.SetUp(_colorId);
                }
            }

            _cover = new MoverCoverController();
            _cover.Bind(model);
            if (_keyInstance != null)
            {
                _cover.Register(_keyInstance.gameObject);
            }
        }

        private void OnMoverReleasedEvent(MoverReleasedFromHolderEvent evt)
        {
            if (evt.Mover == _model)
            {
                AnimateKeyFly();
            }
        }

        private void OnMoverRemovedEvent(MoverRemovedFromGameEvent evt)
        {
            if (evt.Mover == _model)
            {
                AnimateKeyFly();
            }
        }

        // A completed holder never releases its movers, so a key sitting in one would otherwise
        // never reach its lock and the level would deadlock.
        private void OnHolderCompletedEvent(HolderCompletedEvent evt)
        {
            if (evt.Holder == null || _model == null) return;
            if (!HoldsThisMover(evt.Holder)) return;

            AnimateKeyFly();
        }

        private bool HoldsThisMover(Holder holder)
        {
            var movers = holder.Movers;
            for (int i = 0; i < movers.Count; i++)
            {
                if (movers[i] == _model) return true;
            }

            return false;
        }

        private void AnimateKeyFly()
        {
            if (_isFlying || _keyInstance == null) return;

            _isFlying = true;

            // Find target lock view
            var lockView = _lockManager?.GetLockView(_colorId);
            if (lockView == null)
            {
                // No lock view found, clean up key visual immediately
                DestroyOrReturnKey();
                return;
            }

            // Animate flying to keyPivot of lockView
            Transform targetPivot = lockView.KeyPivot;
            Vector3 targetPos = targetPivot != null ? targetPivot.position : lockView.transform.position;
            Quaternion targetRot = targetPivot != null ? targetPivot.rotation : lockView.transform.rotation;

            var currentKey = _keyInstance;
            _cover?.Unregister(currentKey.gameObject);
            _keyInstance = null; // Prevent double animation and clean up references immediately

            var spawner = _spawner;

            Vector3 approachPos = targetPos - Vector3.forward * approachDistance;
            float travelDuration = approachDuration + insertDuration;
            
            currentKey.transform.localScale = Vector3.one;
            currentKey.transform.SetParent(null);
            
            var seq = DOTween.Sequence();
            seq.Append(currentKey.transform.DOMove(approachPos, approachDuration).SetEase(Ease.OutQuad));
            seq.Append(currentKey.transform.DOMove(targetPos, insertDuration).SetEase(Ease.InQuad));
            seq.Insert(0f, currentKey.transform.DORotateQuaternion(targetRot, travelDuration).SetEase(Ease.OutQuad));
            seq.Insert(0f, currentKey.transform.DOScale(flyScalePeak, travelDuration * 0.5f)
                .SetEase(Ease.InOutSine)
                .SetLoops(2, LoopType.Yoyo));
            seq.Append(currentKey.transform
                .DORotate(new Vector3(0f, insertRotateY, 0f), rotateDuration, RotateMode.LocalAxisAdd)
                .SetEase(Ease.OutQuad)
                .SetDelay(0.2f));
            seq.OnComplete(() =>
                {
                    if (lockView != null)
                    {
                        if (lockView.KeyParent != null && currentKey != null)
                        {
                            currentKey.transform.SetParent(lockView.KeyParent, true);
                        }

                        lockView.PlayUnlockAnimation(() =>
                        {
                            _lockManager?.Unlock(_colorId);

                            if (spawner != null && currentKey != null)
                            {
                                spawner.Return(currentKey.gameObject);
                            }
                        });
                    }
                    else if (spawner != null && currentKey != null)
                    {
                        spawner.Return(currentKey.gameObject);
                    }
                });
        }

        private void DestroyOrReturnKey()
        {
            if (_keyInstance != null)
            {
                _cover?.Unregister(_keyInstance.gameObject);

                if (_spawner != null)
                {
                    _spawner.Return(_keyInstance.gameObject);
                }
                else
                {
                    Destroy(_keyInstance.gameObject);
                }
                _keyInstance = null;
            }
        }

        public void Unbind()
        {
            _releaseSub?.Dispose();
            _releaseSub = null;

            _removedSub?.Dispose();
            _removedSub = null;

            _holderCompletedSub?.Dispose();
            _holderCompletedSub = null;

            DestroyOrReturnKey();

            _cover?.Dispose();
            _cover = null;

            _view = null;
            _model = null;
        }
    }
}