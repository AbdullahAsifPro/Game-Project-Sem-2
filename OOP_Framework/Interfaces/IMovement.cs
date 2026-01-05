using System;
using GameFrameWork;

namespace GameFrameWork.Interfaces
{
    public interface IMovement
    {
        void Move(GameObject obj, GameTime gameTime);
    }
}
