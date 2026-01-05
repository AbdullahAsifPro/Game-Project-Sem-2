using System;
using System.Drawing;
using System.Linq;
using GameFrameWork.Movements;

namespace GameFrameWork.Entities
{
    public class BossEnemy : Enemy
    {
        private float shootCooldown = 2.0f;
        private float shootTimer = 0;

        public int MaxHealth { get; set; } = 30;

        public BossEnemy(float x, float y, Player target, RowSide side = RowSide.Bottom) : base(x, y, target)
        {
            Health = 20; // Reduced from 30 for balance
            MaxHealth = 20;
            Damage = 50;
            Size = new SizeF(256, 256);
            Movement = new HorizontalRowMovement(6, side);
            Sprite = Assets.LoadImage("boss")!;
            shootCooldown = 2.5f; // Increased from 2.0 for fairness
        }

        protected override int DamageTaken => 2; // Double damage as requested

        // Senior Dev Juice: Override collision for massive impact
        public override void OnCollision(GameObject other)
        {
            base.OnCollision(other);

            if (Health <= 0)
            {
                // INTENSE Screen Shake for Boss Death
                Game.Instance.UI?.TriggerShake(3.0f);
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            shootTimer += gameTime.DeltaTime;
            if (shootTimer >= shootCooldown)
            {
                Shoot();
                shootTimer = 0;
            }
        }

        private void Shoot()
        {
            var target = Game.Instance.Player;
            if (target == null) return;

            // Calculate base direction toward player
            float centerX = Position.X + Size.Width / 2;
            float centerY = Position.Y + Size.Height / 2;
            float dx = target.Position.X - centerX;
            float dy = target.Position.Y - centerY;
            float baseAngle = (float)Math.Atan2(dy, dx);

            // Fire 3 bullets in a spread
            float spreadAngle = 0.2f; // Radians
            for (int i = -1; i <= 1; i++)
            {
                float angle = baseAngle + (i * spreadAngle);
                PointF dir = new PointF((float)Math.Cos(angle), (float)Math.Sin(angle));
                Game.Instance.AddObject(new SuperBullet(centerX, centerY, dir));
            }
        }
    }
}
