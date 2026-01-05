using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public class VerticalPatrol : IMovement
    {
        private float speed;
        private float minY;
        private float maxY;
        private int direction = 1;

        public VerticalPatrol(float speed, float minY, float maxY)
        {
            this.speed = speed;
            this.minY = minY;
            this.maxY = maxY;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            float moveSpeed = speed * gameTime.DeltaTime * 60;
            obj.Position = new PointF(obj.Position.X, obj.Position.Y + moveSpeed * direction);

            if (obj.Position.Y >= maxY) direction = -1;
            if (obj.Position.Y <= minY) direction = 1;
        }
    }
}
