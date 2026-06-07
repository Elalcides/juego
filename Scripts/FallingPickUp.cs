namespace ProyectoSDL2.Engine.Scripts
{
    public abstract class FallingPickup : GameObject
    {
        protected int speed = 3;

        public FallingPickup(int x, int y) : base(x, y)
        {
        }

        public override void Update()
        {
            transform.Translate(0, speed);
        }
    }
}