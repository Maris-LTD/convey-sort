using System;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }
        public int LinkedTrack { get; set; }
        
        public event Action<bool> OnClickableChanged; 
        public event Action<Mover> OnMoverClicked; 
        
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
            OnMoverClicked?.Invoke(this);
        }
    }
}