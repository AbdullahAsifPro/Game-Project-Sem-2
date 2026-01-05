using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameFrameWork.Entities;
using GameFrameWork.Movements;
using GameFrameWork.Systems;

namespace GameFrameWork
{
    public class LevelManager
    {
        public int CurrentLevel { get; private set; }
        public Bitmap? CurrentBackground { get; private set; }
        public bool LevelComplete { get; private set; }
        
        public int KillsThisLevel { get; private set; }
        public int GoalKills { get; private set; }

        // Senior Logic: Track Boss Spawns to prevent farming/respawning
        private bool lvl2BossSpawned = false;
        private bool lvl3BossTopSpawned = false;
        private bool lvl3BossBottomSpawned = false;

        private Form gameForm; // Changed from GameForm to Form

        public LevelManager(Form form) // Changed constructor parameter type
        {
            gameForm = form; // Changed assignment
        }

        public void StartLevel(int level)
        {
            CurrentLevel = level;
            LevelComplete = false;
            LevelComplete = false;
            KillsThisLevel = 0;
            
            // Reset Boss Flags
            lvl2BossSpawned = false;
            lvl3BossTopSpawned = false;
            lvl3BossBottomSpawned = false;

            Game.Instance.Clear();
            
            // Re-add Player
            Game.Instance.Player = new Player(Game.Instance.ScreenSize.Width/2, Game.Instance.ScreenSize.Height/2);
            Game.Instance.AddObject(Game.Instance.Player);

            ApplyLevelSettings();
            SetupMap();
        }

        private void ApplyLevelSettings()
        {
            switch (CurrentLevel)
            {
                case 1:
                    GoalKills = 10;
                    CurrentBackground = Assets.LoadImage("level1") as Bitmap; 
                    if (CurrentBackground == null) CurrentBackground = new Bitmap(1, 1); // Fallback to avoid null
                    break;
                case 2:
                    GoalKills = 15;
                    CurrentBackground = Assets.LoadImage("level2") as Bitmap; 
                    if (CurrentBackground == null) CurrentBackground = new Bitmap(1, 1);
                    break;
                case 3:
                default:
                    GoalKills = 25;
                    CurrentBackground = Assets.LoadImage("level3") as Bitmap;
                    if (CurrentBackground == null) CurrentBackground = new Bitmap(1, 1);
                    break;
            }
        }

        private void SetupMap()
        {
            // Environment objects are handled by the framework 
            // but currently not placed in these levels as per request.
        }

        public void Update()
        {
            // Drop Ammo Logic - Proactive spawning
            if (Game.Instance.Player != null && Game.Instance.Player.Ammo < 5)
            {
                if (!Game.Instance.Objects.Any(o => o is AmmoPickup && o.IsActive))
                {
                    Random r = new Random();
                    int aw = Math.Max(800, Game.Instance.ScreenSize.Width);
                    int ah = Math.Max(600, Game.Instance.ScreenSize.Height);
                    
                    float spawnX = 0, spawnY = 0;
                    bool spawnFound = false;
                    for (int tries = 0; tries < 10; tries++)
                    {
                        spawnX = r.Next(100, aw - 100);
                        spawnY = r.Next(100, ah - 100);
                        
                        // Check if hitting a solid object
                        RectangleF testBounds = new RectangleF(spawnX, spawnY, 48, 48);
                        bool blocked = Game.Instance.Objects
                            .OfType<EnvironmentObject>()
                            .Any(eo => eo.IsSolid && testBounds.IntersectsWith(eo.Bounds));

                        if (!blocked)
                        {
                            // Avoid spawning directly on player
                            if (Math.Abs(spawnX - Game.Instance.Player.Position.X) > 150 || 
                                Math.Abs(spawnY - Game.Instance.Player.Position.Y) > 150)
                            {
                                spawnFound = true;
                                break;
                            }
                        }
                    }

                    if (spawnFound)
                    {
                        Game.Instance.AddObject(new AmmoPickup(spawnX, spawnY));
                    }
                }
            }

            // Spawning logic
            MaintainZombies();

            // Check goal condition
            if (KillsThisLevel >= GoalKills && !LevelComplete)
            {
                LevelComplete = true;
            }
        }

        private void MaintainZombies()
        {
            int currentEnemies = Game.Instance.Objects.Count(o => o is Enemy && o.IsActive);
            int maxOnScreen = 4; // Default max on screen

            if (CurrentLevel == 2)
            {
                bool bossPresent = Game.Instance.Objects.Any(o => o is BossEnemy && o.IsActive);
                
                // Spawn if not present AND not previously spawned (One-time event)
                if (!bossPresent && !lvl2BossSpawned && KillsThisLevel < GoalKills)
                {
                    SpawnEnemy("Boss_Bottom");
                    lvl2BossSpawned = true;
                }
            }
            else if (CurrentLevel == 3)
            {
                int bossesPresent = Game.Instance.Objects.Count(o => o is BossEnemy && o.IsActive);
                if (bossesPresent < 2 && KillsThisLevel < GoalKills)
                {
                    // Check flags before spawning
                    bool hasTop = Game.Instance.Objects.OfType<BossEnemy>().Any(b => b.Movement is HorizontalRowMovement hrm && hrm.Side == RowSide.Top);
                    bool hasBottom = Game.Instance.Objects.OfType<BossEnemy>().Any(b => b.Movement is HorizontalRowMovement hrm && hrm.Side == RowSide.Bottom);

                    if (!hasTop && !lvl3BossTopSpawned) 
                    {
                        SpawnEnemy("Boss_Top");
                        lvl3BossTopSpawned = true;
                    }
                    if (!hasBottom && !lvl3BossBottomSpawned) 
                    {
                        SpawnEnemy("Boss_Bottom");
                        lvl3BossBottomSpawned = true;
                    }
                }
            }

            if (currentEnemies < maxOnScreen && (KillsThisLevel + currentEnemies) < GoalKills)
            {
                string type = "Standard";
                if (CurrentLevel == 2) type = "Speedster";
                // For level 3, minions are "Standard" type
                
                SpawnEnemy(type);
            }
        }

        private void SpawnEnemy(string type)
        {
            Random r = new Random();
            int w = Game.Instance.ScreenSize.Width;
            int h = Game.Instance.ScreenSize.Height;
            
            float x=0, y=0;
            int side = r.Next(4);
            if(side == 0) { x = r.Next(w); y = -100; }
            if(side == 1) { x = r.Next(w); y = h + 100; }
            if(side == 2) { x = -100; y = r.Next(h); }
            if(side == 3) { x = w + 100; y = r.Next(h); }

            // Use Factory
            Game.Instance.AddObject(EnemyFactory.CreateEnemy(type, x, y, Game.Instance.Player));
        }

        public void RegisterKill() { KillsThisLevel++; } // Moved to the end
    }
}
