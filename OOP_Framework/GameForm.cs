using System;
using System.Drawing;
using System.Windows.Forms;
using GameFrameWork.Entities;
using GameFrameWork.Systems;
using GameFrameWork.Movements;

namespace GameFrameWork
{
    public enum GameState { Menu, Story, Playing, GameOver, Win }

    public partial class GameForm : Form, IGameUI
    {
        private System.Windows.Forms.Timer gameTimer = default!;
        private LevelManager levelManager = default!;
        private UIManager uiManager = default!; // New UIManager 
        
        private GameState currentState = GameState.Menu;
        // private Image menuBg; // Moved to UIManager

        // UI
        private float shakeAmount = 0;
        private float damagePulse = 0;
        private Random random = new Random();

        public GameForm()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "The Zombie Shooter";
            this.DoubleBuffered = true;
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
            this.MouseDown += OnMouseDown;
            this.Resize += (s, e) => { Game.Instance.ScreenSize = this.ClientSize; };
            
            Game.Instance.ScreenSize = this.ClientSize;
            
            levelManager = new LevelManager(this);
            Game.Instance.LevelManager = levelManager; // Link
            Game.Instance.UI = this; // Set UI Reference

            uiManager = new UIManager(this); // Init UIManager

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; 
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            SoundManager.Instance.PlayMusic("menu_music");
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            float dt = 0.016f;
            Game.Instance.GameTime.DeltaTime = dt;

            if (currentState == GameState.Playing)
            {
                Game.Instance.Update(Game.Instance.GameTime);
                levelManager.Update();
                ParticleSystem.Instance.Update(dt);

                // Decay shake
                if (shakeAmount > 0) shakeAmount -= dt * 10;
                if (shakeAmount < 0) shakeAmount = 0;

                // Decay damage pulse
                if (damagePulse > 0) damagePulse -= dt * 2;
                if (damagePulse < 0) damagePulse = 0;

                if (Game.Instance.Player.Health <= 0)
                {
                    currentState = GameState.GameOver;
                    SoundManager.Instance.StopMusic();
                    SoundManager.Instance.PlayAudio("gameover");
                }

                // Level 3 Victory Check
                if (levelManager.CurrentLevel == 3)
                {
                    // Specific Boss Destruction check for Level 3
                    bool anyBossAlive = Game.Instance.Objects.Any(o => o is BossEnemy && o.IsActive);
                    if (!anyBossAlive && levelManager.KillsThisLevel >= levelManager.GoalKills)
                    {
                        currentState = GameState.Win;
                        SoundManager.Instance.StopMusic();
                        SoundManager.Instance.PlayAudio("victory");
                    }
                }
                else if (levelManager.LevelComplete)
                {
                    currentState = GameState.Win; 
                    SoundManager.Instance.StopMusic();
                    SoundManager.Instance.PlayAudio("victory");
                }
            }
            
            Invalidate(); 
        }

        public void ResetGame()
        {
            Game.Instance.Clear();
            if (Game.Instance.Player != null)
            {
                Game.Instance.Player.Health = 100;
                Game.Instance.Player.Score = 0;
                Game.Instance.Player.Ammo = 10;
            }
            
            currentState = GameState.Menu;
            levelManager.StartLevel(1); // Set back to Level 1 state
            
            // Fix: Restart Menu Music when returning to menu
            SoundManager.Instance.PlayMusic("menu_music");
            
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (uiManager != null)
            {
                uiManager.Draw(e.Graphics, currentState, shakeAmount, damagePulse);
            }
        }

        public void TriggerShake(float amount) { shakeAmount = Math.Max(shakeAmount, amount); }
        public void TriggerDamagePulse() { damagePulse = 1.0f; }

        private void OnMouseDown(object? sender, MouseEventArgs e)
        {
            if (currentState == GameState.Menu)
            {
                // Synchronized with new DrawMainMenu coordinates
                if (CheckButton(280, e.Location)) { SoundManager.Instance.PlayAudio("click"); StartMission(1); }
                if (CheckButton(360, e.Location)) { SoundManager.Instance.PlayAudio("click"); StartMission(2); }
                if (CheckButton(440, e.Location)) { SoundManager.Instance.PlayAudio("click"); StartMission(3); }
                if (CheckButton(520, e.Location)) { SoundManager.Instance.PlayAudio("click"); Application.Exit(); }
            }
            else if (currentState == GameState.Story)
            {
                currentState = GameState.Playing;
                SoundManager.Instance.PlayMusic($"level{levelManager.CurrentLevel}_music");
                ParticleSystem.Instance.Clear();
            }
            else if (currentState == GameState.GameOver)
            {
                if (CheckButton(400, e.Location)) { SoundManager.Instance.PlayAudio("click"); levelManager.StartLevel(levelManager.CurrentLevel); currentState = GameState.Playing; SoundManager.Instance.PlayMusic($"level{levelManager.CurrentLevel}_music"); ParticleSystem.Instance.Clear(); }
                if (CheckButton(480, e.Location)) { SoundManager.Instance.PlayAudio("click"); ResetGame(); }
            }
            else if (currentState == GameState.Win)
            {
                if (CheckButton(400, e.Location))
                {
                    SoundManager.Instance.PlayAudio("click");
                    if (levelManager.CurrentLevel < 3) 
                    { 
                        levelManager.StartLevel(levelManager.CurrentLevel + 1); 
                        currentState = GameState.Playing; 
                        SoundManager.Instance.PlayMusic($"level{levelManager.CurrentLevel}_music");
                        ParticleSystem.Instance.Clear();
                    }
                    else ResetGame();
                }
                if (CheckButton(480, e.Location)) { SoundManager.Instance.PlayAudio("click"); levelManager.StartLevel(levelManager.CurrentLevel); currentState = GameState.Playing; SoundManager.Instance.PlayMusic($"level{levelManager.CurrentLevel}_music"); ParticleSystem.Instance.Clear(); }
            }
        }

        private bool CheckButton(int y, Point mouse)
        {
            // Sync with DrawButton rect: new Rectangle(ClientSize.Width / 2 - 200, y, 400, 55)
            return new Rectangle(ClientSize.Width / 2 - 200, y, 400, 55).Contains(mouse);
        }

        private void StartMission(int level)
        {
            currentState = GameState.Story;
            levelManager.StartLevel(level);
            
            // Fix: Stop Menu music immediately so it doesn't bleed into Story/Level
            SoundManager.Instance.StopMusic();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            Input.KeyDown(e.KeyCode);
            if (currentState == GameState.Playing && e.KeyCode == Keys.Space) Game.Instance.Player.Shoot();
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            Input.KeyUp(e.KeyCode);
        }
    }
}
