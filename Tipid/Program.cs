using System;
using System.Windows.Forms;

namespace Tipid
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DataStore.Load();
            Application.Run(new Form1());
        }
    }
}