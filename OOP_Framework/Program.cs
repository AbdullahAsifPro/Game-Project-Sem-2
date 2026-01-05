using System;
using System.Windows.Forms;
using GameFrameWork;

namespace FirstDesktopApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new GameForm());
        }
    }
}
