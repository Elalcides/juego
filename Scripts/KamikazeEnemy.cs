using ProyectoSDL2.Engine.Scripts;
using ProyectoSDL2.Engine;

internal class KamikazeEnemy : Enemy
{
    Animation animation;
    List<Image> images = new List<Image>();

    public KamikazeEnemy(int x, int y) : base(x, y)
    {
        enemyType = Direction.LEFT;
        moveSpeed = 6;
        damage = 10;

        enemyMovement = new leftMovement(transform, moveSpeed);

        images.Add(Engine.LoadImage("assets/enemy/calabaza0.png"));
        images.Add(Engine.LoadImage("assets/enemy/calabaza1.png"));
        images.Add(Engine.LoadImage("assets/enemy/calabaza2.png"));
        images.Add(Engine.LoadImage("assets/enemy/calabaza3.png"));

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

    //void CheckCollision()
    //{
    //    Player player = GameManager.Instace.LevelController.Player;

    //    if (transform.PosX + 70 > player.Transform.PosX &&
    //        transform.PosX < player.Transform.PosX + 100 &&
    //        transform.PosY + 70 > player.Transform.PosY &&
    //        transform.PosY < player.Transform.PosY + 100)
    //    {
    //        player.Health.GetDamaged();

    //        GameManager.Instace.LevelController.GameObjects.Remove(this);
    //    }
    //}
}