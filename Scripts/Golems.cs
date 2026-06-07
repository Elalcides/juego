namespace ProyectoSDL2.Engine.Scripts
{
    internal class Golems : Enemy
    {
        Animation animation;
        List<Image> images = new List<Image>();

        public Golems(int x, int y) : base(x, y)
        {
            enemyType = Direction.DOWN;

            moveSpeed = 1;

            damage = 100;

            enemyMovement = new bottomMovement(transform, moveSpeed);

            images.Add(Engine.LoadImage("assets/enemy/golem0.png"));
            images.Add(Engine.LoadImage("assets/enemy/golem1.png"));
            images.Add(Engine.LoadImage("assets/enemy/golem2.png"));
            images.Add(Engine.LoadImage("assets/enemy/golem3.png"));

            animation = new Animation(images, 0.1f);
        }

        public override void Update()
        {
            Player player = GameManager.Instace.LevelController.Player;

            bool playerLookingDown =
                player.Input.CurrentDirection == Direction.DOWN;

            SetStopped(playerLookingDown);

            base.Update();

            animation.Update();
        }

        public override void Render()
        {
            Engine.Draw(animation.currentFrame, transform.PosX, transform.PosY);
        }
    }
}