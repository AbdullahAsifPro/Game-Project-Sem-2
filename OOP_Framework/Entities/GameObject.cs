using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork
{
    public class GameObject : ICollidable
    {
        public PointF Position { get; set; }
        public SizeF Size { get; set; }
        public PointF Velocity { get; set; }
        public Image? Sprite { get; set; }
        public bool IsActive { get; set; } = true;
        
        public IMovement Movement { get; set; } = default!;
        
        public RectangleF Bounds => new RectangleF(Position, Size);

        // Senior Dev Juice: Forgiving Hitbox (Shrink by 20% to avoid "untouched" collisions)
        public virtual RectangleF CollisionBounds
        {
            get
            {
                float marginW = Size.Width * 0.2f;
                float marginH = Size.Height * 0.2f;
                return new RectangleF(Position.X + marginW, Position.Y + marginH, Size.Width - marginW * 2, Size.Height - marginH * 2);
            }
        }

        public virtual void Update(GameTime gameTime)
        {
            Movement?.Move(this, gameTime);
            // Apply Velocity
            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);
        }

        public virtual void Draw(Graphics g)
        {
            if (Sprite != null)
            {
                g.DrawImage(Sprite, Bounds);
            }
            else
            {
                g.FillRectangle(Brushes.Red, Bounds);
            }
        }
        
        public virtual void OnCollision(GameObject other) { }
    }
}
