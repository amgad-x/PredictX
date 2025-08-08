using System;
using System.Windows.Forms;
using WindowsFormsApp1;
using WindowsFormsApp1.Forms;

namespace WinFormsUI
{
    static class Program
    {
        /// <summary>
        /// Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Starte dein eigenes Formular "Main"
            Application.Run(new Dashboard());
        }
    }
}
