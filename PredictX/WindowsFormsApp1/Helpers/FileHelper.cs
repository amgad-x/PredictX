using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Helpers
{
    public static class FileHelper
    {
        public static void SpeichereAntwort(string inhalt, string pfad = "letzte_api_antwort.json")
        {
            System.IO.File.WriteAllText(pfad, inhalt);
        }
    }
}
