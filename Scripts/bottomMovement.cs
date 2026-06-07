using ProyectoSDL2.Engine.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoSDL2.Engine
{
    internal class bottomMovement: EnemyMovement
    {
        public bottomMovement(Transform newTransform, float speed) : base(newTransform, speed)
        {
            
        }
        protected override void MoveWithSpeed()
        {
            transform.Translate(0, -(int)(speed * speedMultiplier));
        }   
    }
}
