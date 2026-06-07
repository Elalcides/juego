

namespace ProyectoSDL2.Engine.Scripts
{
    public abstract class EnemyMovement
    {
        protected Transform transform;
        protected float speed ;
        protected float speedMultiplier = 1;
        float slowTimer = 0;

       

        public EnemyMovement(Transform newTransform, float NewSpeed) 
        {
            transform = newTransform;
            speed = NewSpeed;
        }

        public void MoveEnemy()
        {

            if (slowTimer > 0)
            {

                slowTimer -= Engine.DeltaTime;
                if (slowTimer <= 0)
                {
                    speedMultiplier = 1f; // Reset speed multiplier when slow down effect ends
                }

            }
            MoveWithSpeed();
        }
        public void Slow(float duration)
        {
            speedMultiplier = 0.5f; // mitad de velocidad
            slowTimer = duration;
        }

        protected abstract void MoveWithSpeed();
    }
}


    