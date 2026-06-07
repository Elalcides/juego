using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoSDL2.Engine.Scripts;
using static System.Net.Mime.MediaTypeNames;

namespace ProyectoSDL2.Engine
{
    internal class EsqueletonsEnemy: Enemy
    {
        Animation animation;
        List<Image> images = new List<Image>();

        public EsqueletonsEnemy(int x, int y) : base(x, y)
        {
            enemyType = Direction.RIGHT;
            moveSpeed = 2;
            damage = 4;

            enemyMovement = new rightMovement(transform, moveSpeed);

            images.Add(Engine.LoadImage("assets/enemy/esqueleto0.png"));
            images.Add(Engine.LoadImage("assets/enemy/esqueleto1.png"));
            images.Add(Engine.LoadImage("assets/enemy/esqueleto2.png"));
            images.Add(Engine.LoadImage("assets/enemy/esqueleto3.png"));

            animation = new Animation(images, 0.1f);
        }

        public override void Update()
        {
            enemyMovement.MoveEnemy();

            animation.Update();

            
        }

        public override void Render()
        {
            Engine.Draw(animation.currentFrame, transform.PosX, transform.PosY);
        }

        void CheckCollision()
        {
            Player player = GameManager.Instace.LevelController.Player;

            if (transform.PosX + 70 > player.Transform.PosX &&
                transform.PosX < player.Transform.PosX + 100 &&
                transform.PosY + 70 > player.Transform.PosY &&
                transform.PosY < player.Transform.PosY + 100)
            {
                player.Health.GetDamaged();

                GameManager.Instace.LevelController.GameObjects.Remove(this);
            }
        }
    }
}
