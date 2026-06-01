using VcGame.GameData;

namespace VcGame.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }

        public Mover(MoverData data)
        {
            Data = data;
        }
    }
}