using ProyectoSDL2.Engine.Scripts;
using ProyectoSDL2.Engine;

internal class ShooterEnemy : Enemy
{
    Animation animation;
    List<Image> images = new List<Image>();

    public ShooterEnemy(int x, int y) : base(x, y)
    {
        enemyType = Direction.UP;
        weapon = new Weapon(transform, enemyType);

        images.Add(Engine.LoadImage("assets/enemy/tirador0.png"));
        images.Add(Engine.LoadImage("assets/enemy/tirador1.png"));
        images.Add(Engine.LoadImage("assets/enemy/tirador2.png"));
        images.Add(Engine.LoadImage("assets/enemy/tirador3.png"));

        animation = new Animation(images, 0.1f);
    }

    public override void Update()
    {
        base.Update();
        animation.Update();
    }

    public override void Render()
    {
        Engine.Draw(animation.currentFrame, transform.PosX, transform.PosY);
    }
}