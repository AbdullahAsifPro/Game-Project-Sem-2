using System;
using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public class ZigZagMovement : IMovement
    {
        private float speed;
        private float amplitude;
        private float frequency;
        private double time;

        public ZigZagMovement(float speed, float amplitude = 5, float frequency = 0.1f)
        {
            this.speed = speed;
            this.amplitude = amplitude;
            this.frequency = frequency;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            time += gameTime.DeltaTime * 60;
            float moveSpeed = speed * gameTime.DeltaTime * 60;

            float xOffset = (float)(Math.Sin(time * frequency) * amplitude);
            
            obj.Position = new PointF(obj.Position.X + xOffset, obj.Position.Y + moveSpeed);
        }
    }
}
