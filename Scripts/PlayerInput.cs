namespace ProyectoSDL2.Engine.Scripts
{
    public class PlayerInput
    {
        float rotation = 0;
        Direction currentDirection = Direction.UP;

        public float Rotation => rotation;
        public Direction CurrentDirection => currentDirection;

        public void Update()
        {
            if (Engine.KeyPress(Engine.KEY_W))
            {
                rotation = 0;
                currentDirection = Direction.UP;
            }

            if (Engine.KeyPress(Engine.KEY_D))
            {
                rotation = 90;
                currentDirection = Direction.RIGHT;
            }

            if (Engine.KeyPress(Engine.KEY_S))
            {
                rotation = 180;
                currentDirection = Direction.DOWN;
            }

            if (Engine.KeyPress(Engine.KEY_A))
            {
                rotation = 270;
                currentDirection = Direction.LEFT;
            }
        }
    }
}