using System.Drawing;
using GameFrameWork.Entities;

namespace GameFrameWork.Entities
{
    public class AmmoPickup : GameObject
    {
        public AmmoPickup(float x, float y)
        {
            Position = new PointF(x, y);
            Size = new SizeF(96, 96); 
            
            Sprite = Assets.LoadImage("ammo_box");
        }
        
        public override void Draw(Graphics g)
        {
            // Draw a high-visibility yellow highlight behind the box
            g.FillEllipse(new SolidBrush(Color.FromArgb(120, Color.Yellow)), Position.X - 10, Position.Y - 10, Size.Width + 20, Size.Height + 20);
            
            if (Sprite != null)
            {
                base.Draw(g);
            }
            else
            {
                g.FillRectangle(Brushes.Green, Bounds);
                g.DrawString("AMMO", new Font("Arial", 10, FontStyle.Bold), Brushes.White, Position);
            }
        }

        public override void OnCollision(GameObject other)
        {
            // Note: Pickup logic is primary handled in Player.OnCollision for reliability
            if (other is Player)
            {
                this.IsActive = false;
            }
        }
    }
}
