using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using WindowsFormsApp1.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class WatchlistControl : UserControl
    {
        

        public WatchlistControl()
        {
            InitializeComponent();
        }

        private async void btnWatchlistAbrufen_Click(object sender, EventArgs e)
        {
            Preise.Items.Clear();

            foreach (string symbol in clbSymbole.CheckedItems)
            {
                string preis = await ApiService.HolePreisAsync(symbol);

                Preise.Items.Add(preis != null
                    ? $"{symbol}: {preis} USD"
                    : $"{symbol}: Fehler oder nicht gefunden");

                lblLetztesUpdate.Text = $"Letztes Update: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
            }
        }
        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            while (Preise.SelectedItems.Count > 0)
            {
                Preise.Items.Remove(Preise.SelectedItems[0]);
            }
        }


        private void clbSymbole_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstErgebnisse_SelectedIndexChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void btnPrevious_Click(object sender, EventArgs e)
        {

            this.Hide();


            var parentForm = this.FindForm() as Dashboard;
            if (parentForm != null)
            {
                parentForm.ShowDashboard();
            }
        }

        private void WatchlistControl_Load(object sender, EventArgs e)
        {

        }
    }
}
