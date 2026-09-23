using System.Collections.Generic;
using System.Linq;
using BallSort.Common.Pooling;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class HiddenMoverView : MonoBehaviour, IMoverViewModifier
    {
        private readonly string _hiddenPrefabSource = "Mechanics/HiddenView";
        private readonly List<Mover> _chainBuffer = new();
        private GameObject _hiddenPrefab;
        private HiddenView _hiddenPrefabInstance;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IGameAudio _audio;
        
        private MoverView _view;
        private Mover _model;
        private HiddenMoverModifier _modifier;

        public void Bind(MoverView view, Mover model)
        {
            _view = view;
            _model = model;
            _modifier = model.Modifiers.OfType<HiddenMoverModifier>().FirstOrDefault();

            _model.OnStateChanged += HandleStateChanged;

            _hiddenPrefab = Resources.Load<GameObject>(_hiddenPrefabSource);
            
            HandleStateChanged();
        }

        private void HandleStateChanged()
        {
            if (_model == null) return;

            // Nắp Hidden chỉ hiện khi Hidden là lớp NGOÀI CÙNG. Nếu còn Camouflage bọc ngoài thì phải
            // nhường hẳn hình ảnh cho nó, không được đọc ColorId (lúc đó ColorId là màu giả != -1 nên
            // sẽ bị hiểu nhầm là đã reveal).
            bool covered = _modifier != null
                ? !_modifier.IsRevealed && _model.IsOutermostMask(_modifier)
                : _model.ColorId == -1;

            if (!covered)
            {
                if (_hiddenPrefabInstance != null)
                {
                    var instance = _hiddenPrefabInstance;
                    _hiddenPrefabInstance = null;

                    // Chỉ chơi animation mở + sfx khi thật sự được reveal. Trường hợp nắp phải nhường
                    // chỗ cho một lớp ngoài thì trả về pool im lặng.
                    if (_modifier == null || _modifier.IsRevealed)
                    {
                        if (ShouldPlayUnlockSfx()) _audio.Play(SfxId.HiddenUnlock, 0.5f);
                        instance.Open(() =>
                        {
                            _spawner.Return(instance.gameObject);
                        });
                    }
                    else
                    {
                        _spawner.Return(instance.gameObject);
                    }
                }
                _view.Display.gameObject.SetActive(true);
            }
            else
            {
                _view.Display.gameObject.SetActive(false);
                // If not revealed and we haven't spawned the hidden visual cover yet:
                if (_hiddenPrefabInstance == null && _hiddenPrefab != null)
                {
                    var go = _spawner.Spawn(_hiddenPrefab, _view.transform.position, _view.transform);
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;
                    _hiddenPrefabInstance = go.GetComponent<HiddenView>();
                }
            }
        }
        
        private bool ShouldPlayUnlockSfx()
        {
            var longMod = LongMoverReception.GetModifier(_model);
            if (longMod != null && !longMod.IsLeader) return false;

            // Cả cụm chained mở cùng lúc: chỉ mắt đầu cụm phát sfx, nếu không sẽ chồng nhiều tiếng.
            if (!ChainedRelease.TryGetLiveBlock(_model, _chainBuffer)) return true;

            return _chainBuffer.Count == 0 || _chainBuffer[0] == _model;
        }

        public void Unbind()
        {
            if (_model != null)
            {
                _model.OnStateChanged -= HandleStateChanged;
                _model = null;
            }
            _modifier = null;

            if (_hiddenPrefabInstance != null)
            {
                _spawner.Return(_hiddenPrefabInstance.gameObject);
                _hiddenPrefabInstance = null;
            }

            if (_view != null && _view.Display != null)
            {
                _view.Display.gameObject.SetActive(true);
            }
            _view = null;
        }
    }
}