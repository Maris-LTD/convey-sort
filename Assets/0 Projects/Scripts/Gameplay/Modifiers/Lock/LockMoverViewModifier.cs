using System;
using System.Linq;
using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using UnityEngine;
using DG.Tweening;

namespace BallSort.Gameplay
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

        [Header("Key Fly Animation")]
        [SerializeField] private float approachDistance = 1f;
        [SerializeField] private float approachDuration = 0.4f;
        [SerializeField] private float insertDuration = 0.2f;
        [SerializeField] private float rotateDuration = 0.2f;
        [SerializeField] private float insertRotateY = 90f;
        [SerializeField] private float flyScalePeak = 1.3f;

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
                var go = _spawner.Spawn(prefab, _view.transform.position - view.transform.forward, _view.transform.rotation, parent);
                _keyInstance = go.GetComponent<KeyView>();
                if (_keyInstance != null)
                {
                    _keyInstance.SetUp(_colorId);
                }
            }
        }

        // private void Update()
        // {
        //     if (!_isFlying && _keyInstance != null && _view != null)
        //     {
        //         _keyInstance.transform.position = _view.transform.position;
        //         _keyInstance.transform.rotation = _view.transform.rotation;
        //     }
        // }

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

            currentKey.StopFloat();

            Vector3 approachPos = targetPos - Vector3.forward * approachDistance;
            float travelDuration = approachDuration + insertDuration;

            currentKey.transform.localScale = Vector3.one;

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
                            if (LockManager.Instance != null)
                            {
                                LockManager.Instance.Unlock(_colorId);
                            }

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