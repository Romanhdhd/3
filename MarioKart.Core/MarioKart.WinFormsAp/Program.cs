using System;
using System.Windows.Forms;
using BusinessLogic;
using Microsoft.Extensions.DependencyInjection;

namespace MarioKart.WinFormsApp
{
    /// <summary>
    /// Содержит точку входа приложения.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using var container = SimpleConfigModule.CreateContainer(args.Contains("--dapper"));
            ILogic logic = container.GetRequiredService<ILogic>();
            Application.Run(new Form1(logic));
        }
    }
}
