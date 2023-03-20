using SomerenModel;
using System;
using System.Security.Policy;
using System.Windows.Forms;

namespace SomerenUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new SomerenUI());
        }
    }
}