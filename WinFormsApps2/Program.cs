
using System;
using System.IO;
using System.Windows.Forms;


namespace WinFormsApps2
{
    internal static class Program
    {
        static string jsonFile = Path.Combine(
            AppContext.BaseDirectory, "books.json");

        static void CreateJsonFile()
        {
            if (!File.Exists(jsonFile))
            {
                File.WriteAllText(jsonFile, "[]");
            }
        }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            CreateJsonFile();

            Application.Run(new Form2());
        }
    }
}
