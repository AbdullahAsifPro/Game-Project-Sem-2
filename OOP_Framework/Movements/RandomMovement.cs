using System;
using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public class RandomMovement : IMovement
    {
        private float speed;
        private Random rand = new Random();
        private int changeDirectionTimer = 0;
        
        public RandomMovement(float speed)
        {
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            changeDirectionTimer--;
            if (changeDirectionTimer <= 0)
            {
                changeDirectionTimer = rand.Next(30, 100); // Change every 0.5 - 1.5 seconds
                
                int xDir = rand.Next(-1, 2); // -1, 0, 1
                int yDir = rand.Next(-1, 2);
                
                float moveSpeed = speed * gameTime.DeltaTime * 60;
                obj.Velocity = new PointF(xDir * moveSpeed, yDir * moveSpeed);
            }
        }
    }
}
