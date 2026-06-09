using System.Collections.Generic;

namespace VcGame.Gameplay
{
    public class HolderEmptiness
    {
        public bool IsEmpty(IReadOnlyList<Mover> movers)
        {
            foreach (var mover in movers)
            {
                if (mover != null)
                {
                    return false;
                }
            }
            
            return true;
        }
    }
}