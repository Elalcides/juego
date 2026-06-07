namespace ProyectoSDL2.Engine.Scripts
{
    public class LevelController
    {
        Player player = null!;
        float winTimer = 0f;
        float timeToWin = 15f;
        public Player Player => player;

        List<GameObject> gameObjects = new List<GameObject>();
        public List<GameObject> GameObjects => gameObjects;

        public void Start()
        {
            player = new Player(450, 400);

            gameObjects.Add(new ShooterEnemy(450, 0));
            gameObjects.Add(new KamikazeEnemy(0, 400));
            gameObjects.Add(new KamikazeEnemy(-200, 400));
            gameObjects.Add(new EsqueletonsEnemy(900,400));
            gameObjects.Add(new EsqueletonsEnemy(1200, 400));
            gameObjects.Add(new EsqueletonsEnemy(1600, 400));
            gameObjects.Add(new Golems(450, 800));

            
            gameObjects.Add(new Shield(500, -100));
            gameObjects.Add(new SlowDown(500, -300));
        }

        public void Update()
        {
            winTimer += Engine.DeltaTime;

            if (winTimer >= timeToWin)
            {
                GameManager.Instace.ChangeGameState(GAME_STATE.WIN);
                return;
            }
            player.Update();

            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
                gameObjects[i].Update();
            }
        }

        public void Render()
        {
            Engine.Clear();
            Engine.Draw("assets/Pantallas/FondoNivel.png", 0, 0);

            player.Render();

            for (int i = 0; i < gameObjects.Count; i++)
            {
                gameObjects[i].Render();
            }

            Engine.Show();
        }

        public void AddBulletToList(Bullet bullet)
        {
            gameObjects.Add(bullet);
        }
    }
}