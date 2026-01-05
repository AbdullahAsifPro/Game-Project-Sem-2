using System.Drawing;
using GameFrameWork.Systems;

namespace GameFrameWork.Entities
{
    public class SuperBullet : GameObject
    {
        public int Damage { get; set; } = 10;
        private float speed = 5f;

        public SuperBullet(float x, float y, PointF direction)
        {
            Position = new PointF(x, y);
            Size = new SizeF(24, 24);
            Velocity = new PointF(direction.X * speed, direction.Y * speed);
            Sprite = Assets.LoadImage("bullet"); // Reuse bullet but scale it or use different one if exists
        }

        public override void Update(GameTime gameTime)
        {
            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);

            if (Position.X < -50 || Position.X > 2000 || Position.Y < -50 || Position.Y > 2000)
                IsActive = false;
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Player p)
            {
                p.Health -= Damage;
                IsActive = false;
                SoundManager.Instance.PlayAudio("hit_player"); // Added as requested
                // SoundManager.Instance.PlayAudio("boss_blast"); // Optional: Keep or remove
                Game.Instance.UI?.TriggerDamagePulse();
                Game.Instance.UI?.TriggerShake(1.5f);
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw larger/glowing bullet
            if (Sprite != null)
            {
                g.DrawImage(Sprite, Bounds);
            }
            else
            {
                g.FillEllipse(Brushes.Red, Bounds);
            }
        }
    }
}
