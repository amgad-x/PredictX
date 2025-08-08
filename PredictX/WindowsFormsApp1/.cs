using System;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace WinFormsUI
{
    public partial class Main : Form
    {
        private readonly HttpClient client = new HttpClient();
        private readonly string apiKey = "G9UKLA0KGJRX3CJ8";
        public Main()
        {
            InitializeComponent();
        }

        private async void btnLoadStock_Click(object sender, EventArgs e)
        {
            string symbol = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol))
            {
                MessageBox.Show("Bitte gib ein Aktiensymbol ein (z. B. AAPL).");
                return;
            }

            string url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";

            try
            {
                string response = await client.GetStringAsync(url);
                JObject json = JObject.Parse(response);

                string price = json["Global Quote"]?["05. price"]?.ToString();

                if (!string.IsNullOrEmpty(price))
                {
                    lblPrice.Text = $"Aktueller Kurs von {symbol}: {price} USD";
                }
                else
                {
                    lblPrice.Text = "Keine Kursdaten gefunden.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Abrufen der Kursdaten:\n" + ex.Message);
            }
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtSymbol = new System.Windows.Forms.TextBox();
            this.btnLoadStock = new System.Windows.Forms.Button();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(145, 139);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(50, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "suchen";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(145, 166);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(93, 16);
            this.lblPrice.TabIndex = 1;
            this.lblPrice.Text = "Aktueller Preis";
            // 
            // txtSymbol
            // 
            this.txtSymbol.Location = new System.Drawing.Point(232, 133);
            this.txtSymbol.Name = "txtSymbol";
            this.txtSymbol.Size = new System.Drawing.Size(100, 22);
            this.txtSymbol.TabIndex = 2;
            // 
            // btnLoadStock
            // 
            this.btnLoadStock.Location = new System.Drawing.Point(375, 133);
            this.btnLoadStock.Name = "btnLoadStock";
            this.btnLoadStock.Size = new System.Drawing.Size(75, 23);
            this.btnLoadStock.TabIndex = 3;
            this.btnLoadStock.Text = "abrufen";
            this.btnLoadStock.UseVisualStyleBackColor = true;
            this.btnLoadStock.Click += new System.EventHandler(this.btnLoadStock_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxLogo.Image")));
            this.pictureBoxLogo.Location = new System.Drawing.Point(23, 13);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(94, 83);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 4;
            this.pictureBoxLogo.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(105, 139);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(21, 21);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // Main
            // 
            this.ClientSize = new System.Drawing.Size(840, 575);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.btnLoadStock);
            this.Controls.Add(this.txtSymbol);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblTitle);
            this.Name = "Main";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblTitle;
        private Label lblPrice;
        private TextBox txtSymbol;
        private Button btnLoadStock;
        private PictureBox pictureBoxLogo;
        private PictureBox pictureBox1;
    }
}
