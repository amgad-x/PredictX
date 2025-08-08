namespace WindowsFormsApp1
{
    partial class WatchlistControl
    {
        private System.Windows.Forms.Button btnLoeschen;
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.CheckedListBox clbSymbole;
        private System.Windows.Forms.Button btnWatchlistAbrufen;
        private System.Windows.Forms.ListBox Preise;
        private System.Windows.Forms.Label lblLetztesUpdate;
        private System.Windows.Forms.Label lblAktienListe;
        private System.Windows.Forms.Label lblErgebnisListe;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatchlistControl));
            this.clbSymbole = new System.Windows.Forms.CheckedListBox();
            this.btnWatchlistAbrufen = new System.Windows.Forms.Button();
            this.Preise = new System.Windows.Forms.ListBox();
            this.lblLetztesUpdate = new System.Windows.Forms.Label();
            this.btnLoeschen = new System.Windows.Forms.Button();
            this.lblErgebnisListe = new System.Windows.Forms.Label();
            this.lblAktienListe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // clbSymbole
            // 
            this.clbSymbole.BackColor = System.Drawing.Color.White;
            this.clbSymbole.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbSymbole.FormattingEnabled = true;
            this.clbSymbole.Items.AddRange(new object[] {
            "AAPL",
            "MSFT",
            "GOOG",
            "TSLA",
            "AMZN",
            "META",
            "NVDA",
            "BRK-B",
            "JPM",
            "XOM",
            "BTC-USD",
            "ETH-USD",
            "NFLX",
            "INTC",
            "DIS"});
            this.clbSymbole.Location = new System.Drawing.Point(74, 108);
            this.clbSymbole.Name = "clbSymbole";
            this.clbSymbole.Size = new System.Drawing.Size(186, 306);
            this.clbSymbole.TabIndex = 3;
            this.clbSymbole.SelectedIndexChanged += new System.EventHandler(this.clbSymbole_SelectedIndexChanged);
            // 
            // btnWatchlistAbrufen
            // 
            this.btnWatchlistAbrufen.BackColor = System.Drawing.Color.White;
            this.btnWatchlistAbrufen.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWatchlistAbrufen.Location = new System.Drawing.Point(74, 420);
            this.btnWatchlistAbrufen.Name = "btnWatchlistAbrufen";
            this.btnWatchlistAbrufen.Size = new System.Drawing.Size(160, 34);
            this.btnWatchlistAbrufen.TabIndex = 4;
            this.btnWatchlistAbrufen.Text = "Watchlist abrufen";
            this.btnWatchlistAbrufen.UseVisualStyleBackColor = false;
            this.btnWatchlistAbrufen.Click += new System.EventHandler(this.btnWatchlistAbrufen_Click);
            // 
            // Preise
            // 
            this.Preise.BackColor = System.Drawing.Color.White;
            this.Preise.FormattingEnabled = true;
            this.Preise.ItemHeight = 16;
            this.Preise.Location = new System.Drawing.Point(389, 106);
            this.Preise.Name = "Preise";
            this.Preise.Size = new System.Drawing.Size(198, 308);
            this.Preise.TabIndex = 5;
            this.Preise.SelectedIndexChanged += new System.EventHandler(this.lstErgebnisse_SelectedIndexChanged);
            // 
            // lblLetztesUpdate
            // 
            this.lblLetztesUpdate.BackColor = System.Drawing.Color.White;
            this.lblLetztesUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLetztesUpdate.Location = new System.Drawing.Point(626, 324);
            this.lblLetztesUpdate.Name = "lblLetztesUpdate";
            this.lblLetztesUpdate.Size = new System.Drawing.Size(150, 34);
            this.lblLetztesUpdate.TabIndex = 6;
            this.lblLetztesUpdate.Text = "Letztes Update: ";
            this.lblLetztesUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.BackColor = System.Drawing.Color.White;
            this.btnLoeschen.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoeschen.Location = new System.Drawing.Point(389, 420);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(150, 34);
            this.btnLoeschen.TabIndex = 8;
            this.btnLoeschen.Text = "Auswahl löschen";
            this.btnLoeschen.UseVisualStyleBackColor = false;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click);
            // 
            // lblErgebnisListe
            // 
            this.lblErgebnisListe.BackColor = System.Drawing.Color.Gray;
            this.lblErgebnisListe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblErgebnisListe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErgebnisListe.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblErgebnisListe.Location = new System.Drawing.Point(389, 58);
            this.lblErgebnisListe.Name = "lblErgebnisListe";
            this.lblErgebnisListe.Size = new System.Drawing.Size(160, 34);
            this.lblErgebnisListe.TabIndex = 0;
            this.lblErgebnisListe.Text = "Kursübersicht:";
            // 
            // lblAktienListe
            // 
            this.lblAktienListe.BackColor = System.Drawing.Color.Gray;
            this.lblAktienListe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblAktienListe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAktienListe.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblAktienListe.Location = new System.Drawing.Point(69, 58);
            this.lblAktienListe.Name = "lblAktienListe";
            this.lblAktienListe.Size = new System.Drawing.Size(126, 34);
            this.lblAktienListe.TabIndex = 1;
            this.lblAktienListe.Text = "Aktienliste:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "Watchlist";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrevious
            // 
            this.btnPrevious.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrevious.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPrevious.BackgroundImage")));
            this.btnPrevious.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrevious.Location = new System.Drawing.Point(15, 516);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(69, 70);
            this.btnPrevious.TabIndex = 10;
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // WatchlistControl
            // 
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblErgebnisListe);
            this.Controls.Add(this.lblAktienListe);
            this.Controls.Add(this.clbSymbole);
            this.Controls.Add(this.Preise);
            this.Controls.Add(this.btnWatchlistAbrufen);
            this.Controls.Add(this.lblLetztesUpdate);
            this.Controls.Add(this.btnLoeschen);
            this.Name = "WatchlistControl";
            this.Size = new System.Drawing.Size(1000, 666);
            this.Load += new System.EventHandler(this.WatchlistControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPrevious;
    }
}
