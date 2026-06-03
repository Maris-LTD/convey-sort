using System;
using VcGame.GameData;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }
        public int LinkedTrack { get; set; }
        
        public event Action<bool> OnClickableChanged; 
        
        private bool _canClick;
        public bool CanClick => _canClick;

        public Mover(MoverData data)
        {
            Data = data;
        }

        public void SetClickable(bool clickable)
        {
            _canClick = clickable;
            OnClickableChanged?.Invoke(clickable);
        }
        
        public void OpenToClick()
        {
            SetClickable(true);
        }
        
        public void HandleMoverClicked()
        {
            GameplayEventBus.Publish(new MoverClickedEvent { Mover = this });
        }
    }
}