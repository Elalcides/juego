namespace ProyectoSDL2.Engine.Scripts
{
    public class Bullet : GameObject
    {
        int damage = 3;
        Direction bulletType;

        public int Damage => damage;
        public Direction BulletType => bulletType;

        public Bullet(int x, int y, Direction type) : base(x, y)
        {
            bulletType = type;
        }

        public override void Update()
        {
            switch (bulletType)
            {
                case Direction.UP:
                    transform.Translate(0, 7);
                    break;

                case Direction.DOWN:
                    transform.Translate(0, -7);
                    break;

                case Direction.LEFT:
                    transform.Translate(7, 0);
                    break;

                case Direction.RIGHT:
                    transform.Translate(-7, 0);
                    break;
            }
        }

        public override void Render()
        {
            Engine.Draw("assets/bullet.png", transform.PosX, transform.PosY);
        }
    }
}