using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoSDL2.Engine.Scripts
{
    public class SlowDown : GameObject, IsSlowdown
    {
        int speed = 2;
        public override void Update()
        {
            transform.Translate(0, speed);
        }
        public SlowDown(int x, int y) : base(x, y)
        {
        }

        public override void Render()
        {
            Engine.Draw("assets/slowingDown.png", transform.PosX, transform.PosY);
        }

        public void SlowDownEffect()
        {
            for (int i = 0; i < GameManager.Instace.LevelController.GameObjects.Count; i++)
            {
                GameObject g = GameManager.Instace.LevelController.GameObjects[i];

                if (g is Enemy enemy)
                {
                    enemy.ActivateSlowDown(); 
                    
                    // Enemy e = (Enemy)g;
                    //e.UpdateSpeed(0.5f);
                }
            }

            GameManager.Instace.LevelController.GameObjects.Remove(this);
        }
    }
}
