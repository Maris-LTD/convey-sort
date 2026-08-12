using System;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class HiddenMoverModifier : IMoverModifier, IColorMaskMoverModifier
    {
        [Inject] private readonly IEventBus _eventBus;
        private Mover _mover;
        private bool _isRevealed;

        private IDisposable _releaseCompletedSub;
        private IDisposable _setupSub;
        private IDisposable _spawnSub;
        private IDisposable _removedSub;

        public void Initialize(Mover mover)
        {
            _mover = mover;

            _releaseCompletedSub = _eventBus.SubscribeAsDisposable<HolderReleaseCompletedEvent>(OnHolderReleaseCompleted);
            _setupSub = _eventBus.SubscribeAsDisposable<LevelSetUpEvent>(OnLevelSetUp);
            _spawnSub = _eventBus.SubscribeAsDisposable<HolderSpawnedEvent>(OnHolderSpawned);
            _removedSub = _eventBus.SubscribeAsDisposable<MoverRemovedFromGameEvent>(OnMoverRemoved);
        }

        public bool IsRevealed => _isRevealed;

        // Hidden là lớp trong, Camouflage bọc ngoài nó.
        public int MaskLayer => MaskLayers.Hidden;
        public bool IsMaskActive => !_isRevealed;
        public int MaskedColorId => -1;

        // Lớp ngụy trang vừa bị bóc: giờ Hidden mới bắt đầu tính điều kiện reveal của mình.
        public void OnOuterMaskRemoved()
        {
            CheckRevealState();
        }

        public bool ModifyCanClick(bool currentCanClick)
        {
            if (_isRevealed) return currentCanClick;

            // Còn lớp ngoài (Camouflage) thì Hidden nằm im: người chơi vẫn phải di chuyển được ball
            // theo lớp ngoài, nếu không park sẽ không bao giờ lấp đầy được để bóc lớp đó ra.
            if (!IsOutermostMask()) return currentCanClick;

            return false;
        }

        // Màu ẩn được cấp qua MaskedColorId; Mover.ColorId tự chọn lớp ngoài cùng.
        public int ModifyColorId(int currentColorId) => currentColorId;

        private bool IsOutermostMask() => _mover != null && _mover.IsOutermostMask(this);

        public bool ModifyCanShuffle(bool canShuffle)
        {
            return canShuffle;
        }

        private void OnLevelSetUp(LevelSetUpEvent evt)
        {
            CheckRevealState();
        }

        private void OnHolderSpawned(HolderSpawnedEvent evt)
        {
            if (evt.Holder.Movers.Contains(_mover))
            {
                CheckRevealState();
            }
        }

        private void OnHolderReleaseCompleted(HolderReleaseCompletedEvent evt)
        {
            if (_isRevealed) return;

            var holder = evt.Holder;
            if (holder.Movers.Contains(_mover))
            {
                CheckRevealState();
            }
        }

        private void CheckRevealState()
        {
            if (_isRevealed) return;

            // Còn lớp ngoài che thì chưa tới lượt Hidden — reveal lúc này sẽ làm mất luôn lớp trong
            // khi lớp ngoài được bóc.
            if (!IsOutermostMask()) return;

            var holder = FindMyHolder();
            if (holder == null) return;

            // Long ball chiếm 2 slot cùng cột nhưng là MỘT viên: nắp Hidden phải mở theo nửa trước
            // (leader). Nửa sau luôn bị chính leader chắn nên tự nó sẽ không bao giờ đủ điều kiện.
            int anchorIndex = holder.Movers.IndexOf(RevealAnchor());
            if (anchorIndex == -1) return;

            int width = holder.Width;
            if (anchorIndex < width || holder.Movers[anchorIndex - width] == null)
            {
                Reveal();
            }
        }

        private Mover RevealAnchor()
        {
            var group = LongMoverReception.GetModifier(_mover)?.Group;
            return group != null && group.IsComplete ? group.Leader : _mover;
        }

        private Holder FindMyHolder()
        {
            return _mover?.GetHolder?.Invoke();
        }

        private void OnMoverRemoved(MoverRemovedFromGameEvent evt)
        {
            if (evt.Mover == _mover)
            {
                Reveal();
            }
        }

        private void Reveal()
        {
            if (_isRevealed) return;

            _isRevealed = true;
            _mover.NotifyStateChanged();
            _mover.SetClickable(true);

            var holder = FindMyHolder();
            holder?.UpdateClickableMovers();

            RevealLongPartner();
        }

        // Hai nửa của long ball phải mở cùng lúc, nếu không nửa sau sẽ ở lại dưới nắp Hidden vĩnh viễn.
        private void RevealLongPartner()
        {
            var partner = LongMoverReception.GetModifier(_mover)?.Group?.Other(_mover);
            if (partner == null) return;

            foreach (var mod in partner.Modifiers)
            {
                if (mod is HiddenMoverModifier hidden) hidden.RevealAsLongPartner();
            }
        }

        private void RevealAsLongPartner()
        {
            if (_isRevealed) return;
            // Nửa này còn bị Camouflage bọc ngoài: giữ Hidden lại, OnOuterMaskRemoved sẽ mở sau.
            if (!IsOutermostMask()) return;

            Reveal();
        }

        public void Dispose()
        {
            _releaseCompletedSub?.Dispose();
            _setupSub?.Dispose();
            _spawnSub?.Dispose();
            _removedSub?.Dispose();
        }
    }
}