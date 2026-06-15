using System;
using VcGame.GameData;
using VcGame.Gameplay.Events;
using VcGame.Gameplay.Services;

namespace VcGame.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }
        public int LinkedTrack { get; set; }
        public Func<Holder> GetHolder { get; set; }
        
        public event Action<bool> OnClickableChanged; 
        public event Action<Mover> OnClicked;
        
        private readonly System.Collections.Generic.List<IMoverModifier> _modifiers = new();
        public System.Collections.Generic.IReadOnlyList<IMoverModifier> Modifiers => _modifiers;
        
        public event Action OnStateChanged;

        private bool _canClick;
        private IGameStatusService _gameStatusService;
        
        public bool CanClick
        {
            get
            {
                bool result = _canClick;
                var holder = GetHolder?.Invoke();
                if (holder != null)
                {
                    foreach (var mod in holder.Modifiers)
                    {
                        result = mod.ModifyCanClickMover(this, result);
                    }
                }

                foreach (var mod in _modifiers)
                {
                    result = mod.ModifyCanClick(result);
                }
                return result;
            }
        }

        public bool CanShuffle
        {
            get
            {
                bool result = true;
                foreach (var modifier in _modifiers)
                {
                    result = modifier.ModifyCanShuffle(result);
                }

                return result;
            }
        }

        public int ColorId
        {
            get
            {
                int color = Data.colorId;
                foreach (var mod in _modifiers)
                {
                    color = mod.ModifyColorId(color);
                }
                return color;
            }
        }

        public int TrueColorId => Data.colorId;

        public Mover(MoverData data, IGameStatusService statusService)
        {
            Data = data;
            _gameStatusService = statusService;
        }

        public void AddModifier(IMoverModifier modifier)
        {
            _modifiers.Add(modifier);
            modifier.Initialize(this);
        }

        public void NotifyStateChanged()
        {
            OnStateChanged?.Invoke();
        }

        public void SetClickable(bool clickable)
        {
            _canClick = clickable;
            OnClickableChanged?.Invoke(CanClick);
        }

        public void Dispose()
        {
            foreach (var mod in _modifiers)
            {
                mod.Dispose();
            }
            _modifiers.Clear();
        }
        
        public void OpenToClick()
        {
            SetClickable(true);
        }
        
        public void HandleMoverClicked()
        {
            if (_gameStatusService == null  || _gameStatusService.CurrentStatus != GameStatus.InGame)
            {
                return;                
            }
            OnClicked?.Invoke(this);
        }
    }
}