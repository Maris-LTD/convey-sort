using System.Linq;
using BallSort.Common.Pooling;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class CamouflageMoverViewModifier : MonoBehaviour, IMoverViewModifier
    {
        private const string ViewPath = "Mechanics/CamouflageView";

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IGameAudio _audio;

        private MoverView _view;
        private Mover _model;
        private CamouflageMoverModifier _modifier;
        private CamouflageView _shellInstance;
        private MoverCoverController _cover;
        private bool _peelHandled;

        public void Bind(MoverView view, Mover model)
        {
            _view = view;
            _model = model;
            _modifier = model.Modifiers.OfType<CamouflageMoverModifier>().FirstOrDefault();
            if (_modifier == null) return;

            // Subscribe sau MoverDisplay (nó được SetUp trong MoverView.Bind trước khi view modifier
            // được AddComponent) nên material ngụy trang luôn ghi đè được RefreshVisual.
            _model.OnStateChanged += HandleStateChanged;

            // Ball đã bị lột trước khi view bind (peel lúc StartLevel, hoặc view lấy lại từ pool):
            // không dựng vỏ và không phát sfx lột, MoverDisplay đã sơn đúng màu thật.
            if (!_modifier.IsCamouflaged)
            {
                _peelHandled = true;
                return;
            }

            SpawnShell();

            _cover = new MoverCoverController();
            _cover.Bind(model);
            if (_cover.IsCovered && _shellInstance != null)
            {
                _cover.Register(_shellInstance.gameObject);
            }

            HandleStateChanged();
        }

        private void HandleStateChanged()
        {
            if (_modifier == null || _view == null) return;

            if (_modifier.IsCamouflaged)
            {
                ApplyCamouflageMaterial();
                return;
            }

            if (_peelHandled) return;
            _peelHandled = true;

            _audio?.Play(SfxId.HiddenUnlock, 0.5f);

            if (_shellInstance == null) return;

            var instance = _shellInstance;
            _shellInstance = null;
            _cover?.Unregister(instance.gameObject);
            instance.Open(() => _spawner.Return(instance.gameObject));
        }

        // MoverDisplay đã sơn ball bằng main material của màu camo; ghi đè bằng material ngụy trang
        // (cùng màu nhưng có hoạ tiết) để người chơi phân biệt được camo ball với ball thường cùng màu.
        private void ApplyCamouflageMaterial()
        {
            // Lớp che khác (Hidden) đang phủ ngoài thì nó sở hữu hình ảnh, camo không được ghi đè.
            if (_model.OutermostActiveMask() != null) return;

            var display = _view.Display;
            if (display == null || display.DisplayRenderer == null) return;

            var db = display.ColorConfigDb;
            if (db == null) return;

            var material = db.GetCamouflageMaterial(_model.Data.colorId);
            if (material == null) return;

            display.DisplayRenderer.sharedMaterial = material;
        }

        private void SpawnShell()
        {
            if (_spawner == null || _view == null) return;

            var prefab = Resources.Load<GameObject>(ViewPath);
            if (prefab == null) return;

            var go = _spawner.Spawn(prefab, _view.transform.position, _view.transform);
            go.transform.localRotation = Quaternion.identity;
            _shellInstance = go.GetComponent<CamouflageView>();
            if (_shellInstance != null)
            {
                _shellInstance.SetUp(_model.Data.colorId, _view.Display != null ? _view.Display.ColorConfigDb : null);
            }
        }

        public void Unbind()
        {
            if (_model != null)
            {
                _model.OnStateChanged -= HandleStateChanged;
                _model = null;
            }

            if (_shellInstance != null)
            {
                _cover?.Unregister(_shellInstance.gameObject);
                if (_spawner != null) _spawner.Return(_shellInstance.gameObject);
                _shellInstance = null;
            }

            _cover?.Dispose();
            _cover = null;
            _modifier = null;
            _peelHandled = false;
            _view = null;
        }
    }
}
