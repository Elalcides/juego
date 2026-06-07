namespace ProyectoSDL2.Engine.Scripts
{
    public class Shield : GameObject, IsShield
    {
        int speed = 2;

        public Shield(int x, int y) : base(x, y)
        {
        }

        public override void Update()
        {
            transform.Translate(0, speed);
        }

        public override void Render()
        {
            Engine.Draw("assets/Shield.png", transform.PosX, transform.PosY);
        }

        public void ProtectEffect()
        {
            GameManager.Instace.LevelController.Player.Health.AddShield();
            GameManager.Instace.LevelController.GameObjects.Remove(this);
        }
    }
}