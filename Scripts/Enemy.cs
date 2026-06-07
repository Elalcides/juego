using ProyectoSDL2.Engine.Scripts;

public class Enemy : GameObject
{
    protected int damage = 1;
    protected float moveSpeed = 3f;

    protected bool isStopped = false;

    protected Direction enemyType;

    protected EnemyMovement enemyMovement;
    protected Weapon weapon;

    public int Damage => damage;

    public Direction EnemyType => enemyType;

    public Enemy(int x, int y) : base(x, y)
    {
    }

    public override void Update()
    {
        if (!isStopped)
        {
            enemyMovement?.MoveEnemy();
        }

        weapon?.Shoot();
    }

    public override void Render()
    {

    }

    public void ActivateSlowDown()
    {
        enemyMovement?.Slow(2f);
    }

    public void SetStopped(bool value)
    {
        isStopped = value;
    }
}

