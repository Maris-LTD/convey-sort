using System;
using System.Linq;
using UnityEngine;
using VcGame.Common.Pooling;
using VcGame.Gameplay.Events;
using DG.Tweening;

namespace VcGame.Gameplay
{
    public class LockMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private const string KeyViewPath = "Mechanics/Key";

        private MoverView _view;
        private Mover _model;
        private ISpawner _spawner;
        private KeyView _keyInstance;
        private IDisposable _releaseSub;
        private IDisposable _removedSub;
        private int _colorId;
        private bool _isFlying;

        public void Bind(MoverView view, Mover model, ISpawner spawner)
        {
            _view = view;
            _model = model;
            _spawner = spawner;
            _isFlying = false;

            var keyMod = _model.Modifiers.OfType<LockMoverModifier>().FirstOrDefault();
            if (keyMod == null) return;

            _colorId = keyMod.LockColorId;

            _releaseSub = GameplayEventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(OnMoverReleasedEvent);
            _removedSub = GameplayEventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(OnMoverRemovedEvent);

            var prefab = Resources.Load<GameObject>(KeyViewPath);
            if (prefab != null && _spawner != null)
            {
                Transform parent = LockManager.Instance != null ? LockManager.Instance.transform : _view.transform;
                var go = _spawner.Spawn(prefab, _view.transform.position, _view.transform.rotation, parent);
                _keyInstance = go.GetComponent<KeyView>();
                if (_keyInstance != null)
                {
                    _keyInstance.SetUp(_colorId);
                }
            }
        }

        private void Update()
        {
            if (!_isFlying && _keyInstance != null && _view != null)
            {
                _keyInstance.transform.position = _view.transform.position;
                _keyInstance.transform.rotation = _view.transform.rotation;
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

        private void AnimateKeyFly()
        {
            if (_isFlying || _keyInstance == null) return;

            _isFlying = true;

            // Find target lock view
            var lockView = LockManager.Instance != null ? LockManager.Instance.GetLockView(_colorId) : null;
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
            _keyInstance = null; // Prevent double animation and clean up references immediately

            var spawner = _spawner;

            currentKey.transform.DOMove(targetPos, 0.6f).SetEase(Ease.OutQuad);
            currentKey.transform.DORotateQuaternion(targetRot, 0.6f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    var currentLock = lockView;
                    
                    if (currentLock != null)
                    {
                        currentLock.PlayUnlockAnimation(() =>
                        {
                            if (LockManager.Instance != null)
                            {
                                LockManager.Instance.Unlock(_colorId);
                            }
                        });
                    }

                    if (spawner != null && currentKey != null)
                    {
                        spawner.Return(currentKey.gameObject);
                    }
                });
        }

        private void DestroyOrReturnKey()
        {
            if (_keyInstance != null)
            {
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

            DestroyOrReturnKey();

            _view = null;
            _model = null;
            _spawner = null;
        }
    }
}