using System;
using System.Drawing;
using GameFrameWork.Entities;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Movements
{
    public class ChasePlayerMovement : IMovement
    {
        private Player target;
        private float speed;

        public ChasePlayerMovement(Player target, float speed)
        {
            this.target = target;
            this.speed = speed;
        }

        public void Move(GameObject gameObject, GameTime gameTime)
        {
            if (target == null) return;

            float moveAmount = speed; 
            float vx = 0;
            float vy = 0;

            if (Math.Abs(gameObject.Position.X - target.Position.X) > moveAmount)
            {
                if (gameObject.Position.X < target.Position.X) vx = moveAmount;
                else vx = -moveAmount;
            }

            if (Math.Abs(gameObject.Position.Y - target.Position.Y) > moveAmount)
            {
                if (gameObject.Position.Y < target.Position.Y) vy = moveAmount;
                else vy = -moveAmount;
            }

            // --- AXIS-SEPARATED MOVEMENT (SLIDING LOGIC) ---
            
            // 1. Try X Movement
            float originalX = gameObject.Position.X;
            gameObject.Position = new PointF(originalX + vx, gameObject.Position.Y);
            
            bool xBlocked = Game.Instance.Objects
                .OfType<EnvironmentObject>()
                .Any(eo => eo.IsSolid && gameObject.Bounds.IntersectsWith(eo.Bounds));
            
            if (xBlocked)
            {
                gameObject.Position = new PointF(originalX, gameObject.Position.Y);
                vx = 0; // Prevent velocity-based sprite flipping issues
            }

            // 2. Try Y Movement
            float originalY = gameObject.Position.Y;
            gameObject.Position = new PointF(gameObject.Position.X, originalY + vy);
            
            bool yBlocked = Game.Instance.Objects
                .OfType<EnvironmentObject>()
                .Any(eo => eo.IsSolid && gameObject.Bounds.IntersectsWith(eo.Bounds));
            
            if (yBlocked)
            {
                gameObject.Position = new PointF(gameObject.Position.X, originalY);
                vy = 0;
            }

            gameObject.Velocity = new PointF(vx, vy);
        }
    }
}
