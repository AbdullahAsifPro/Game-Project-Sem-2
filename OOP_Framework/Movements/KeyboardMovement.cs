using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GameFrameWork.Interfaces;
using GameFrameWork.Entities;

namespace GameFrameWork.Movements
{
    public class KeyboardMovement : IMovement
    {
        private float speed;
        public string Facing { get; private set; } = "up";


        public KeyboardMovement(float speed)
        {
            this.speed = speed;
        }

        public void Move(GameObject obj, GameTime gameTime) // Restored Move method signature
        {
            Size liveScreenSize = Game.Instance.ScreenSize;
            float moveSpeed = speed * gameTime.DeltaTime * 60; // Added moveSpeed variable
            float nextX = obj.Position.X;
            float nextY = obj.Position.Y;

            if (Input.IsKeyPressed(Keys.Left)) { nextX -= moveSpeed; Facing = "left"; }
            if (Input.IsKeyPressed(Keys.Right)) { nextX += moveSpeed; Facing = "right"; }
            if (Input.IsKeyPressed(Keys.Up)) { nextY -= moveSpeed; Facing = "up"; }
            if (Input.IsKeyPressed(Keys.Down)) { nextY += moveSpeed; Facing = "down"; }

            RectangleF nextBounds = new RectangleF(nextX, nextY, obj.Size.Width, obj.Size.Height);
            
            bool blocked = Game.Instance.Objects
                .OfType<Entities.EnvironmentObject>() // Corrected namespace
                .Any(eo => eo.IsSolid && nextBounds.IntersectsWith(eo.Bounds));

            if (!blocked)
            {
                obj.Position = new PointF(nextX, nextY);
            }
            else
            {
                // Try sliding - check X only
                RectangleF xBounds = new RectangleF(nextX, obj.Position.Y, obj.Size.Width, obj.Size.Height);
                if (!Game.Instance.Objects.OfType<Entities.EnvironmentObject>().Any(eo => eo.IsSolid && xBounds.IntersectsWith(eo.Bounds))) // Corrected namespace
                {
                    obj.Position = new PointF(nextX, obj.Position.Y);
                }
                else
                {
                    // Check Y only
                    RectangleF yBounds = new RectangleF(obj.Position.X, nextY, obj.Size.Width, obj.Size.Height);
                    if (!Game.Instance.Objects.OfType<Entities.EnvironmentObject>().Any(eo => eo.IsSolid && yBounds.IntersectsWith(eo.Bounds))) // Corrected namespace
                    {
                        obj.Position = new PointF(obj.Position.X, nextY);
                    }
                }
            }

            // Clamping Logic
            if (obj.Position.X < 0) obj.Position = new PointF(0, obj.Position.Y);
            if (obj.Position.X > liveScreenSize.Width - obj.Size.Width) 
                obj.Position = new PointF(liveScreenSize.Width - obj.Size.Width, obj.Position.Y);
            
            if (obj.Position.Y < 0) obj.Position = new PointF(obj.Position.X, 0); 
            if (obj.Position.Y > liveScreenSize.Height - obj.Size.Height) 
                obj.Position = new PointF(obj.Position.X, liveScreenSize.Height - obj.Size.Height);
        }
    }
}
