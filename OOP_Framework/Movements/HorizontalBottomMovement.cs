using System;
using System.Drawing;
using GameFrameWork.Interfaces;
using GameFrameWork.Entities;

namespace GameFrameWork.Movements
{
    public class HorizontalBottomMovement : IMovement
    {
        private float speed;
        private int direction = 1;

        public HorizontalBottomMovement(float speed)
        {
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            float vx = speed * direction;
            float vy = 0;

            // Force to bottom region (accounting for boss size to keep it visible)
            float h = Game.Instance.ScreenSize.Height;
            float margin = 20; 
            float targetY = h - obj.Size.Height - margin;
            
            // If the boss is spawned off-screen (e.g. at h+100), this will pull it up.
            // If it's too high, it will pull it down.
            obj.Position = new PointF(obj.Position.X, targetY);

            float nextX = obj.Position.X + vx;

            // Ping-pong at screen edges
            if (nextX <= 0 || nextX >= Game.Instance.ScreenSize.Width - obj.Size.Width)
            {
                direction *= -1;
                vx = speed * direction;
                nextX = obj.Position.X + vx;
            }

            obj.Velocity = new PointF(vx, vy);
            obj.Position = new PointF(nextX, targetY);
        }
    }
}
