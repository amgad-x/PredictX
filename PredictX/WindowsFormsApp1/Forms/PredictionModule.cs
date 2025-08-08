using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourNamespace.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class PredictionModule : UserControl
    {
        public PredictionModule()
        {
            InitializeComponent();
            _predictionService = new PredictionService("0JMTKVIJHHKQTFHG");
        }
        private PredictionService _predictionService;
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            this.Hide();

            
            var parentForm = this.FindForm() as Dashboard;
            if (parentForm != null)
            {
                parentForm.ShowDashboard();
            }
        }

        private void PredictionModule_Load(object sender, EventArgs e)
        {

        }

        private async void btnVorhersagen_Click(object sender, EventArgs e)
        {
            string symbol = txtSymbol.Text.Trim();

            if (string.IsNullOrWhiteSpace(symbol))
            {
                MessageBox.Show("Bitte geben Sie ein Symbol ein.");
                return;
            }

            progressBar.Style = ProgressBarStyle.Marquee;
            btnVorhersagen.Enabled = false;

            try
            {
                var result = await _predictionService.TrainAndPredictAsync(symbol);

                if (result == null)
                {
                    MessageBox.Show("Vorhersage fehlgeschlagen. Möglicherweise unzureichende Daten oder API-Fehler.");
                }
                else
                {
                    lblVorhersage.Text = $"{result.Forecast:F2} $";
                    lblRMSE.Text = $"{result.RMSE:F4}";
                    lblRSquared.Text = $"{result.RSquared:F4}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                btnVorhersagen.Enabled = true;
            }
        }

        private void lblRSquared_Click(object sender, EventArgs e)
        {

        }

        private void lblVorhersage_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void progressBar_Click(object sender, EventArgs e)
        {

        }

        private void txtSymbol_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
