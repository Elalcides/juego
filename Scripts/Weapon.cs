namespace ProyectoSDL2.Engine.Scripts
{
    public class Weapon
    {
        float timer = 0;

        private Transform transform;
        private Direction direction;

        public Weapon(Transform enemyTransform, Direction enemyDirection)
        {
            transform = enemyTransform;
            direction = enemyDirection;
        }

        public void Shoot()
        {
            timer += Program.DeltaTime;

            if (timer >= 2)
            {
                GameManager.Instace.LevelController.AddBulletToList(
                    new Bullet(transform.PosX, transform.PosY, direction)
                );

                timer = 0;
            }
        }
    }
}