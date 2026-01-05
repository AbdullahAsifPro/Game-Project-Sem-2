using System;
using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public class RandomPatrolMovement : IMovement
    {
        private float speed;
        private Random rand = new Random();
        private int timer = 0;
        private PointF currentDir;

        public RandomPatrolMovement(float speed)
        {
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            timer--;
            if (timer <= 0)
            {
                timer = rand.Next(30, 100);
                currentDir = new PointF(rand.Next(-1, 2), rand.Next(-1, 2));
            }

            float s = speed * gameTime.DeltaTime * 60;
            obj.Position = new PointF(obj.Position.X + currentDir.X * s, obj.Position.Y + currentDir.Y * s);
        }
    }
}
