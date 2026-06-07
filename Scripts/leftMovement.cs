using ProyectoSDL2.Engine.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoSDL2.Engine
{
    internal class leftMovement: EnemyMovement
    {
        public leftMovement(Transform transform, float speed) : base(transform, speed)
        {
        }
        protected override void MoveWithSpeed()
        {
            transform.Translate((int)(speed * speedMultiplier), 0);
        }
    }
}
