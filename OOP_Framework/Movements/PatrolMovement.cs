using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public enum PatrolDirection { Horizontal, Vertical }

    public class PatrolMovement : IMovement
    {
        private float speed;
        private float min;
        private float max;
        private PatrolDirection direction;
        private int currentDir = 1;

        public PatrolMovement(float speed, float min, float max, PatrolDirection direction)
        {
            this.speed = speed;
            this.min = min;
            this.max = max;
            this.direction = direction;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            float moveSpeed = speed * gameTime.DeltaTime * 60;

            if (direction == PatrolDirection.Horizontal)
            {
                obj.Velocity = new PointF(moveSpeed * currentDir, 0);
                if (obj.Position.X >= max) currentDir = -1;
                if (obj.Position.X <= min) currentDir = 1;
            }
            else
            {
                obj.Velocity = new PointF(0, moveSpeed * currentDir);
                if (obj.Position.Y >= max) currentDir = -1;
                if (obj.Position.Y <= min) currentDir = 1;
            }
        }
    }
}
