using System;
using System.IO;

namespace GameFrameWork.Systems
{
    public static class SaveSystem
    {
        private static string saveFile = "save.txt";

        public static void Save(int highScore, int levelUnlocked)
        {
            try
            {
                File.WriteAllLines(saveFile, new string[] { highScore.ToString(), levelUnlocked.ToString() });
            }
            catch { }
        }

        public static (int highScore, int levelUnlocked) Load()
        {
            if (File.Exists(saveFile))
            {
                try
                {
                    string[] lines = File.ReadAllLines(saveFile);
                    if (lines.Length >= 2)
                    {
                        return (int.Parse(lines[0]), int.Parse(lines[1]));
                    }
                }
                catch { }
            }
            return (0, 1);
        }
    }
}
