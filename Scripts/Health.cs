using ProyectoSDL2.Engine;

public class Health
{
    public event Action OnDie;

    int health = 15;
    int shieldCount = 0;
    int maxShield = 3;

    public int ShieldCount => shieldCount;

    public void AddShield()
    {
        if (shieldCount < maxShield)
        {
            shieldCount += 1;
            Engine.Debug($"tengo escudo/s: {shieldCount}");
        }
        else
        {
            Engine.Debug("escudo al maximo");
        }
    }

    public void GetDamaged(int damage = 1)
    {
        if (shieldCount > 0)
        {
            shieldCount -= 1;
            Engine.Debug($"bloqueo el danio. escudos restantes: {shieldCount}");
            return;
        }

        health -= damage;
        Engine.Debug($"Vida: {health}");

        if (health <= 0)
        {
            OnDie?.Invoke();
        }
    }
}