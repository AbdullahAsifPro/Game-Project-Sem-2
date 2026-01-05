using System.Drawing;
using GameFrameWork;

namespace GameFrameWork.Interfaces
{
    public interface ICollidable
    {
        RectangleF Bounds { get; }
        void OnCollision(GameObject other);
    }
}
