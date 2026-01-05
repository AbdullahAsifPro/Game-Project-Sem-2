using System;
using System.Drawing;
using GameFrameWork.Interfaces;
using GameFrameWork.Entities;

namespace GameFrameWork.Movements
{
    public enum RowSide { Top, Bottom }

    public class HorizontalRowMovement : IMovement
    {
        public float Speed { get; private set; }
        public RowSide Side { get; private set; }
        private int direction = 1;

        public HorizontalRowMovement(float speed, RowSide side)
        {
            this.Speed = speed;
            this.Side = side;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            float dtSpeed = Speed * gameTime.DeltaTime * 60;
            float vx = dtSpeed * direction;

            float h = Game.Instance.ScreenSize.Height;
            float w = Game.Instance.ScreenSize.Width;
            float margin = 50; 
            float targetY;

            if (Side == RowSide.Top)
            {
                targetY = margin;
            }
            else
            {
                targetY = h - obj.Size.Height - margin;
            }
            
            // Snap Y to row immediately
            obj.Position = new PointF(obj.Position.X, targetY);

            float nextX = obj.Position.X + vx;

            // Ping-pong at screen edges with robust clamping
            if (nextX <= 0)
            {
                nextX = 0;
                direction = 1; // Force move right
            }
            else if (nextX >= w - obj.Size.Width)
            {
                nextX = w - obj.Size.Width;
                direction = -1; // Force move left
            }

            // Important: We set Velocity and let GameObject.Update handle the position increment,
            // OR we set Position here and set Velocity to zero. 
            // To stay consistent with the framework's Velocity application in GameObject.Update,
            // we calculate the required Velocity to reach nextX in one frame.
            obj.Velocity = new PointF(nextX - obj.Position.X, 0);
        }
    }
}
