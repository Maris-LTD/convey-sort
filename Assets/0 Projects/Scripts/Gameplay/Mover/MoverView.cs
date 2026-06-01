using UnityEngine;

namespace VcGame.Gameplay
{
    public class MoverView : MonoBehaviour
    {
        [SerializeField] private MoverDisplay display;
        
        private Mover _mover;
        
        public void Bind(Mover mover)
        {
            _mover = mover;
            
            display.SetUp(mover.Data);
        }
    }
}