using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Services
{
    public static class ApiService
    {
        private static readonly string apiKey = "0JMTKVIJHHKQTFHG";

        public static async Task<string> HolePreisAsync(string symbol)
        {
            string url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string antwort = await client.GetStringAsync(url);
                    System.IO.File.WriteAllText("letzte_api_antwort.json", antwort);

                    JObject daten = JObject.Parse(antwort);
                    if (antwort.Contains("Note") || daten["Global Quote"] == null)
                        return null;

                    return daten["Global Quote"]?["05. price"]?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Abrufen des Preises:\n" + ex.Message);
                return null;
            }
        }
    }
}
