using System.Drawing;
using System.Windows.Forms;
using GameFrameWork.Movements;
using GameFrameWork.Systems;

namespace GameFrameWork.Entities
{
    public class Player : GameObject
    {
        // Commander Ali must deliver the antidote
        public string Name { get; set; } = "Zombie Shooter";
        public int Health { get; set; } = 100;
        public int Ammo { get; set; } = 10; 
        public int Score { get; set; } = 0;
        
        private string facing = "up";

        public Player(float x, float y)
        {
            Position = new PointF(x, y);
            Size = new SizeF(100, 100); 
            
            Movement = new KeyboardMovement(40); 
            
            Sprite = Assets.LoadImage("player_up"); 
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            
            if (Movement is KeyboardMovement km)
            {
                if (!string.IsNullOrEmpty(km.Facing)) 
                {
                    facing = km.Facing;
                    Sprite = Assets.LoadImage($"player_{facing}");
                }
            }
        }

        public void Shoot()
        {
            if (Ammo <= 0)
            {
                // Optional: Play "Click" empty sound could be added here
                return; 
            }

            Ammo--;
            
            float bx = Position.X + Size.Width/2 - 10;
            float by = Position.Y + Size.Height/2 - 10;
            
            if(facing == "up") by -= 20;
            if(facing == "down") by += 20;
            if(facing == "left") bx -= 20;
            if(facing == "right") bx += 20;

            Bullet b = new Bullet(bx, by, facing);
            b.Sprite = Assets.LoadImage("bullet");
            b.Size = new SizeF(20, 20);
            Game.Instance.AddObject(b);

            SoundManager.Instance.PlayAudio("shoot");
        }
        
        public override void OnCollision(GameObject other)
        {
            if (other is Enemy)
            {
                Health -= 1;
                SoundManager.Instance.PlayAudio("hit_player");
                Game.Instance.UI?.TriggerDamagePulse();
                Game.Instance.UI?.TriggerShake(1.2f);
            }
            if (other is AmmoPickup)
            {
                Ammo += 10; // Only Ammo as requested
                // Health increase removed based on user feedback
                other.IsActive = false;
                SoundManager.Instance.PlayAudio("pickup");
                ParticleSystem.Instance.CreateBurst(other.Position.X, other.Position.Y, Color.LightBlue, 15);
            }
        }
    }
}
