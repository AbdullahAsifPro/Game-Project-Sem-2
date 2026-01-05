using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GameFrameWork.Entities;
using GameFrameWork.Systems;

namespace GameFrameWork
{
    public class Game
    {
        private static Game? instance;
        public static Game Instance => instance ??= new Game();

        public List<GameObject> Objects { get; private set; } = new List<GameObject>();
        public Size ScreenSize { get; set; }
        public GameTime GameTime { get; set; } = new GameTime();

        public Player Player { get; set; } = default!;
        public LevelManager LevelManager { get; set; } = default!; // Set by GameForm
        public IGameUI UI { get; set; } = default!;
        
        private CollisionSystem collisionSystem = new CollisionSystem();

        private Game() { }

        public void AddObject(GameObject obj)
        {
            Objects.Add(obj);
        }

        public void Update(GameTime gameTime)
        {
            var activeObjects = Objects.Where(o => o.IsActive).ToList();
            foreach (var obj in activeObjects)
            {
                obj.Update(gameTime);
            }
            
            collisionSystem.Update(activeObjects);
            
            Objects.RemoveAll(o => !o.IsActive);
        }

        public void Draw(Graphics g)
        {
            // Senior Dev Optimization: Sort objects by type for correct Z-Ordering
            // 1. Environment & Pickups (Ground Layer)
            // 2. Interactive Entities (Enemies, Boss)
            // 3. Player & Projectiles (Top Layer)
            
            var drawOrder = Objects.Where(o => o.IsActive)
                .OrderBy(o => o is Bullet ? 4 : (o is Player ? 3 : (o is Enemy ? 2 : (o is AmmoPickup ? 1 : 0))))
                .ToList();

            foreach (var obj in drawOrder)
            {
                obj.Draw(g);
            }
        }
        
        public void Clear()
        {
            Objects.Clear();
        }
    }
}
