using System;
using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }

        public event Action<bool> OnClickableChanged; 
        public event Action<Mover> OnMoverClicked; 
        
        public Mover(MoverData data)
        {
            Data = data;
        }

        public void OpenToClick()
        {
            OnClickableChanged?.Invoke(true);
        }
        
        public void HandleMoverClicked()
        {
            OnMoverClicked?.Invoke(this);
        }
    }
}