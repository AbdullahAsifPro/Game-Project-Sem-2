using System.Drawing;

namespace GameFrameWork.Entities
{
    public class Bullet : GameObject
    {
        private string direction;
        private float speed = 15;

        public Bullet(float x, float y, string direction)
        {
            Position = new PointF(x, y);
            Size = new SizeF(5, 5);
            this.direction = direction;
        }

        public override void Update(GameTime gameTime)
        {
            float s = speed * gameTime.DeltaTime * 60;
            
            if (direction == "left") Position = new PointF(Position.X - s, Position.Y);
            if (direction == "right") Position = new PointF(Position.X + s, Position.Y);
            if (direction == "up") Position = new PointF(Position.X, Position.Y - s);
            if (direction == "down") Position = new PointF(Position.X, Position.Y + s);

            // Cleanup bounds
             if (Position.X < 0 || Position.X > Game.Instance.ScreenSize.Width ||
                Position.Y < 0 || Position.Y > Game.Instance.ScreenSize.Height)
            {
                IsActive = false;
            }
        }
        
        public override void OnCollision(GameObject other)
        {
            if (other is Enemy)
            {
                this.IsActive = false;
            }
        }
        
        public override void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Yellow, Bounds);
        }
    }
}
