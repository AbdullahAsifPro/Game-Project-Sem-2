using System;
using System.Drawing;
using GameFrameWork.Movements;
using GameFrameWork.Systems;

namespace GameFrameWork.Entities
{
    public class Enemy : GameObject
    {
        public int Health { get; set; } = 1;
        public int Damage { get; set; } = 1;
        protected float hitTimer = 0;
        private const float HitDuration = 0.1f;

        public Enemy(float x, float y, Player target)
        {
            Position = new PointF(x, y);
            Size = new SizeF(160, 160);
            Sprite = Assets.LoadImage("zup");
            
            Movement = new ChasePlayerMovement(target, 1.5f); // Reduced from 2.0 for fairer play
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            
            if (hitTimer > 0)
                hitTimer -= gameTime.DeltaTime;

            float dx = Velocity.X; 
            float dy = Velocity.Y;

            if (Math.Abs(dx) > 0.1f || Math.Abs(dy) > 0.1f)
            {
                if (Math.Abs(dx) > Math.Abs(dy))
                {
                    if (dx > 0) Sprite = Assets.LoadImage("zright")!;
                    else Sprite = Assets.LoadImage("zleft")!;
                }
                else
                {
                    if (dy > 0) Sprite = Assets.LoadImage("zdown")!;
                    else Sprite = Assets.LoadImage("zup")!;
                }
            }
        }

        public override void Draw(Graphics g)
        {
            if (Sprite != null)
            {
                if (hitTimer > 0)
                {
                    // Draw with a red tint/overlay
                    g.DrawImage(Sprite, Bounds);
                    using (var brush = new SolidBrush(Color.FromArgb(120, 255, 0, 0)))
                    {
                        g.FillRectangle(brush, Bounds);
                    }
                }
                else
                {
                    g.DrawImage(Sprite, Bounds);
                }
            }
            else
            {
                g.FillRectangle(hitTimer > 0 ? Brushes.White : Brushes.Red, Bounds);
            }
        }

        protected virtual int DamageTaken => 1;

        public override void OnCollision(GameObject other)
        {
            if (other is Bullet)
            {
                Health -= DamageTaken;
                hitTimer = HitDuration; // Visual feedback
                if (Health <= 0)
                {
                    hitTimer = 0; // Stop flashing immediately on death
                    IsActive = false;
                    Game.Instance.LevelManager?.RegisterKill();
                    Game.Instance.Player.Score++;
                    
                    // Try death sound, fallback to hit sound if missing
                    string deathSound = "death_enemy";
                    if (!File.Exists(Path.Combine(Assets.Root, deathSound + ".wav")) && 
                        !File.Exists(Path.Combine(Assets.Root, deathSound + ".mp3")))
                    {
                        deathSound = "hit_enemy";
                    }
                    SoundManager.Instance.PlayAudio(deathSound);

                    // Senior Dev Juice
                    ParticleSystem.Instance.CreateBurst(Position.X + Size.Width/2, Position.Y + Size.Height/2, Color.DarkRed, 12);
                    Game.Instance.UI?.TriggerShake(0.8f);
                }
                else
                {
                    SoundManager.Instance.PlayAudio("hit_enemy");
                    ParticleSystem.Instance.CreateBurst(Position.X + Size.Width/2, Position.Y + Size.Height/2, Color.Red, 4);
                    Game.Instance.UI?.TriggerShake(0.2f);
                }
            }
            
            if (other is Player p)
            {
                p.Health -= Damage;
                // this.IsActive = false; // logic simplified: Enemy persists!
                
                // Add pushback or cooldown to prevent instant melting?
                // For now, simple contact damage.
            }
        }
    }
}
