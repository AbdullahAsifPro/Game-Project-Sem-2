using System;
using System.Drawing;
using System.IO;

namespace GameFrameWork
{
    public static class Assets
    {
        public static string Root = Path.Combine(AppContext.BaseDirectory, "Assets");

        private static Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public static Image? LoadImage(string name)
        {
            if (cache.ContainsKey(name)) return cache[name];

            try
            {
                // Try extension variations
                string[] exts = { ".png", ".jpg", ".bmp", ".gif" };
                foreach (var ext in exts)
                {
                    string path = Path.Combine(Root, name + ext);
                    if (File.Exists(path))
                    {
                        Bitmap bmp = new Bitmap(path);
                        bmp.MakeTransparent(Color.White); // Standard White transparency for pixel art
                        cache[name] = bmp; // Access caching
                        return bmp;
                    }
                }
                return null;
            }
            catch { return null; }
        }
    }
}
