using System.Drawing;
using GameFrameWork.Interfaces;

namespace GameFrameWork.Entities
{
    public class EnvironmentObject : GameObject, ICollidable
    {
        public bool IsSolid { get; set; } = true;

        public EnvironmentObject(float x, float y, float width, float height, string spriteName)
        {
            Position = new PointF(x, y);
            Size = new SizeF(width, height);
            Sprite = Assets.LoadImage(spriteName);
        }

        public override void OnCollision(GameObject other)
        {
            // Usually EnvironmentObjects are static and blocking.
            // Logic for blocking would be in the moving object's collision check
            // or handled by the CollisionSystem if it supports physics.
        }
    }
}
