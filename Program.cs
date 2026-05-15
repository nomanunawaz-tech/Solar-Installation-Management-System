using FinalProject_G29.UI;

namespace FinalProject_G29
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
<<<<<<< HEAD
            Application.Run(new PrpertiesUI());
=======
//<<<<<<< HEAD
            //Application.Run(new Dashboard());
//=======
            Application.Run(new Dashboard());
//>>>>>>> 87c4a3404f928750f16bd9868cf7bbdcc58bd3f2
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
        }
    }
}