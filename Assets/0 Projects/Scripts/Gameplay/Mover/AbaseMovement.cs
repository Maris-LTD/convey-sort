namespace BallSort.Gameplay
{
    public abstract class AbaseMovement
    {
        protected readonly MovementContext movementContext;

        protected AbaseMovement(MovementContext movementContext)
        {
            this.movementContext = movementContext;
        }

        public abstract void Enter();
        public abstract void Exit();
        public virtual void Update() {}
    }
}
