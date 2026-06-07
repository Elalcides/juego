namespace ProyectoSDL2.Engine.Scripts
{
    public class Player : GameObject
    {
        PlayerInput input;
        Health health;

        bool isActive = true;

        public PlayerInput Input => input;
        public Health Health => health;

        public Player(int startPosX, int startPosY) : base(startPosX, startPosY)
        {
            health = new Health();

            input = new PlayerInput();

            health.OnDie += Death;
        }

        public override void Update()
        {
            if (!isActive)
                return;

            input.Update();

            CollisionCheck();
        }

        public override void Render()
        {
            if (!isActive)
                return;

            Engine.Draw(
                "assets/PLAYER.png",
                transform.PosX,
                transform.PosY,
                input.Rotation
            );
        }

        void Death()
        {
           
                Engine.Debug("Jugador muerto");

                isActive = false;

                GameManager.Instace.ChangeGameState(GAME_STATE.END);
            
        }

        public void CollisionCheck()
        {
            for (int i = GameManager.Instace.LevelController.GameObjects.Count - 1; i >= 0; i--)
            {
                GameObject g = GameManager.Instace.LevelController.GameObjects[i];

                if (transform.PosX + 100 > g.Transform.PosX &&
                    transform.PosX < g.Transform.PosX + 70 &&
                    transform.PosY + 100 > g.Transform.PosY &&
                    transform.PosY < g.Transform.PosY + 70)
                {
                    if (g is Enemy enemy)
                    {
                        int finalDamage = enemy.Damage;

                        if (input.CurrentDirection == enemy.EnemyType)
                        {
                            finalDamage = 1;

                            Engine.Debug("Daño reducido por mirar al enemigo");
                        }

                        health.GetDamaged(finalDamage);

                        GameManager.Instace.LevelController.GameObjects.Remove(g);
                    }
                    else if (g is Bullet bullet)
                    {
                        int finalDamage = bullet.Damage;

                        if (input.CurrentDirection == bullet.BulletType)
                        {
                            finalDamage = 1;

                            Engine.Debug("Daño reducido por mirar la bala");
                        }

                        health.GetDamaged(finalDamage);

                        GameManager.Instace.LevelController.GameObjects.Remove(g);
                    }
                    else if (g is IPickup pickup)
                    {
                        pickup.DoEffect();

                        GameManager.Instace.LevelController.GameObjects.Remove(g);
                    }
                    else if (g is IsShield shield)
                    {
                        shield.ProtectEffect();

                        GameManager.Instace.LevelController.GameObjects.Remove(g);
                    }
                    else if (g is IsSlowdown slowdown)
                    {
                        slowdown.SlowDownEffect();

                        GameManager.Instace.LevelController.GameObjects.Remove(g);
                    }
                }
            }
        }
    }
}