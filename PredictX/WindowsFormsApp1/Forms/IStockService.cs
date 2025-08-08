using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WindowsFormsApp1.Models;


namespace WindowsFormsApp1
{
    public partial class IStockService : UserControl
    {
        private readonly string apiKey = "G9UKLA0KGJRX3CJ8";
        private readonly StockApiClient apiClient;

        public IStockService()
        {
            InitializeComponent();
            apiClient = new StockApiClient(apiKey);
            ConfigureChart();
        }

        private void ConfigureChart()
        {
            chartStockPrices1.Series.Clear();
            chartStockPrices1.ChartAreas.Clear();

            ChartArea chartArea = new ();
            chartStockPrices1.ChartAreas.Add(chartArea);

            Series series = new()
            {
                Name = "StockCandles",
                ChartType = SeriesChartType.Candlestick,
                XValueType = ChartValueType.DateTime,
                BorderWidth = 1,
            };

            series["PriceUpColor"] = "Green";
            series["PriceDownColor"] = "Red";
            series["OpenCloseStyle"] = "Triangle";
            series["PointWidth"] = "1.0";

            chartStockPrices1.Series.Add(series);
        }


        private async void btnLoadStock_Click_1(object sender, EventArgs e)
        {
            string symbol = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol))
            {
                MessageBox.Show("Bitte gib ein Aktiensymbol ein (z. B. AAPL).");
                return;
            }

            try
            {
                int tage = 100;
                switch (cmbTimeRange.SelectedItem?.ToString())
                {
                    case "seit 1 Tag":
                        tage = 1;
                        break;
                    case "seit einer Woche":
                        tage = 7;
                        break;
                    case "seit einem Monat":
                        tage = 30;
                        break;
                    case "seit 100 Tagen":
                        tage = 100;
                        break;
                }
                // Aktuellen Kurs abrufen
                var price = await apiClient.GetCurrentPriceAsync(symbol);
                lblPrice.Text = price != null
                    ? $"Aktueller Kurs: {price} USD"
                    : "Kein aktueller Kurs gefunden.";

                // Historische Daten
                var candles = await apiClient.GetHistoricalCandlesAsync(symbol);

                DateTime startDate = DateTime.Today.AddDays(-tage);

                var filteredCandles = candles
                    .Where(c => c.Date >= startDate)
                    .OrderBy(c => c.Date)
                    .ToList();

                chartStockPrices1.Series["StockCandles"].Points.Clear();

                foreach (var candle in filteredCandles)
                {
                    int index = chartStockPrices1.Series["StockCandles"].Points.AddXY(candle.Date, candle.High);
                    var point = chartStockPrices1.Series["StockCandles"].Points[index];
                    point.YValues = [candle.High, candle.Low, candle.Open, candle.Close];
                }

                FormatChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden:\n" + ex.Message);
            }
        }


        private void FormatChart()
        {
            var axisX = chartStockPrices1.ChartAreas[0].AxisX;
            axisX.LabelStyle.Format = "dd.MM";
            axisX.LabelStyle.Angle = -45;
            axisX.IntervalType = DateTimeIntervalType.Days;
            axisX.Interval = 7;
            axisX.MajorGrid.Enabled = false;
            axisX.Title = "Datum";





            var axisY = chartStockPrices1.ChartAreas[0].AxisY;
            axisY.MajorGrid.LineColor = Color.LightGray;
            axisY.LabelStyle.Format = "0.00";
            axisY.Title = "Kurs in USD";


        }


        private void btnPrevious_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            var parentForm = this.FindForm() as Dashboard;
            if (parentForm != null)
            {
                parentForm.ShowDashboard();
            }
        }

        private void chartStockPrices1_Click(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }
    }
}
