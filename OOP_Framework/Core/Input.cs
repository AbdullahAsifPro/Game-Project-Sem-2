using System.Collections.Generic;
using System.Windows.Forms;

namespace GameFrameWork
{
    public static class Input
    {
        private static HashSet<Keys> keys = new HashSet<Keys>();

        public static void KeyDown(Keys key)
        {
            if (!keys.Contains(key)) keys.Add(key);
        }

        public static void KeyUp(Keys key)
        {
            if (keys.Contains(key)) keys.Remove(key);
        }

        public static bool IsKeyPressed(Keys key)
        {
            return keys.Contains(key);
        }
    }
}
