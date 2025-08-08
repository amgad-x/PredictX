using System;
using System.Windows.Forms;
using WindowsFormsApp1.Helpers;


namespace WindowsFormsApp1
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                lblWelcome.Text = $"Willkommen, {Session.CurrentUser.Username}!";
            }
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnHistorie = new System.Windows.Forms.Button();
            this.btnShow3_Click = new System.Windows.Forms.Button();
            this.btnShow2_Click = new System.Windows.Forms.Button();
            this.btnShow1_Click = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.userControl31 = new WindowsFormsApp1.Settings();
            this.userControl11 = new WindowsFormsApp1.IStockService();
            this.userControl21 = new WindowsFormsApp1.PredictionModule();
            this.watchlistControl = new WindowsFormsApp1.WatchlistControl();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.btnHistorie);
            this.panel1.Controls.Add(this.btnShow3_Click);
            this.panel1.Controls.Add(this.btnShow2_Click);
            this.panel1.Controls.Add(this.btnShow1_Click);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 666);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1_Paint);
            // 
            // btnHistorie
            // 
            this.btnHistorie.BackColor = System.Drawing.Color.Black;
            this.btnHistorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistorie.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnHistorie.Location = new System.Drawing.Point(0, 356);
            this.btnHistorie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHistorie.Name = "btnHistorie";
            this.btnHistorie.Size = new System.Drawing.Size(200, 121);
            this.btnHistorie.TabIndex = 3;
            this.btnHistorie.Text = "Watchlist";
            this.btnHistorie.UseVisualStyleBackColor = false;
            this.btnHistorie.Click += new System.EventHandler(this.BtnHistorie_Click);
            // 
            // btnShow3_Click
            // 
            this.btnShow3_Click.BackColor = System.Drawing.Color.Transparent;
            this.btnShow3_Click.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnShow3_Click.BackgroundImage")));
            this.btnShow3_Click.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnShow3_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow3_Click.Location = new System.Drawing.Point(0, 580);
            this.btnShow3_Click.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnShow3_Click.Name = "btnShow3_Click";
            this.btnShow3_Click.Size = new System.Drawing.Size(95, 86);
            this.btnShow3_Click.TabIndex = 2;
            this.btnShow3_Click.UseVisualStyleBackColor = false;
            this.btnShow3_Click.Click += new System.EventHandler(this.BtnShow3_Click_Click);
            // 
            // btnShow2_Click
            // 
            this.btnShow2_Click.BackColor = System.Drawing.Color.Black;
            this.btnShow2_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow2_Click.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnShow2_Click.Location = new System.Drawing.Point(-3, 240);
            this.btnShow2_Click.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnShow2_Click.Name = "btnShow2_Click";
            this.btnShow2_Click.Size = new System.Drawing.Size(203, 121);
            this.btnShow2_Click.TabIndex = 1;
            this.btnShow2_Click.Text = "Prognose";
            this.btnShow2_Click.UseVisualStyleBackColor = false;
            this.btnShow2_Click.Click += new System.EventHandler(this.BtnShow2_Click_Click);
            // 
            // btnShow1_Click
            // 
            this.btnShow1_Click.BackColor = System.Drawing.Color.Black;
            this.btnShow1_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow1_Click.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnShow1_Click.Location = new System.Drawing.Point(0, 126);
            this.btnShow1_Click.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnShow1_Click.Name = "btnShow1_Click";
            this.btnShow1_Click.Size = new System.Drawing.Size(200, 121);
            this.btnShow1_Click.TabIndex = 0;
            this.btnShow1_Click.Text = "Entdecken";
            this.btnShow1_Click.UseVisualStyleBackColor = false;
            this.btnShow1_Click.Click += new System.EventHandler(this.BtnShow1_Click_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.GrayText;
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.lblWelcome);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(951, 666);
            this.panel2.TabIndex = 3;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel2_Paint);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(377, 627);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(224, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Powerd by Team Alligator";
            this.label3.Click += new System.EventHandler(this.Label3_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblWelcome.Location = new System.Drawing.Point(363, 54);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(136, 25);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Willkommen!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Click += new System.EventHandler(this.Label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dashboard";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panel2);
            this.panelMain.Controls.Add(this.pictureBox1);
            this.panelMain.Controls.Add(this.userControl31);
            this.panelMain.Controls.Add(this.userControl11);
            this.panelMain.Controls.Add(this.userControl21);
            this.panelMain.Controls.Add(this.watchlistControl);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1051, 666);
            this.panelMain.TabIndex = 1;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelMain_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(951, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 666);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.PictureBox1_Click);
            // 
            // userControl31
            // 
            this.userControl31.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.userControl31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControl31.Location = new System.Drawing.Point(0, 0);
            this.userControl31.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.userControl31.Name = "userControl31";
            this.userControl31.Size = new System.Drawing.Size(1051, 666);
            this.userControl31.TabIndex = 2;
            this.userControl31.Load += new System.EventHandler(this.UserControl31_Load);
            // 
            // userControl11
            // 
            this.userControl11.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.userControl11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControl11.Location = new System.Drawing.Point(0, 0);
            this.userControl11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.userControl11.Name = "userControl11";
            this.userControl11.Size = new System.Drawing.Size(1051, 666);
            this.userControl11.TabIndex = 0;
            this.userControl11.Load += new System.EventHandler(this.UserControl11_Load);
            // 
            // userControl21
            // 
            this.userControl21.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.userControl21.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("userControl21.BackgroundImage")));
            this.userControl21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControl21.Location = new System.Drawing.Point(0, 0);
            this.userControl21.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.userControl21.Name = "userControl21";
            this.userControl21.Size = new System.Drawing.Size(1051, 666);
            this.userControl21.TabIndex = 1;
            this.userControl21.Load += new System.EventHandler(this.UserControl21_Load);
            // 
            // watchlistControl
            // 
            this.watchlistControl.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.watchlistControl.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("watchlistControl.BackgroundImage")));
            this.watchlistControl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.watchlistControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.watchlistControl.Location = new System.Drawing.Point(0, 0);
            this.watchlistControl.Name = "watchlistControl";
            this.watchlistControl.Size = new System.Drawing.Size(1051, 666);
            this.watchlistControl.TabIndex = 6;
            this.watchlistControl.Visible = false;
            this.watchlistControl.Load += new System.EventHandler(this.WatchlistControl_Load);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 666);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }


        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnShow3_Click;
        private System.Windows.Forms.Button btnShow2_Click;
        private System.Windows.Forms.Button btnShow1_Click;
        private Settings userControl31;
        private PredictionModule userControl21;
        private IStockService userControl11;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnHistorie;
        private WatchlistControl watchlistControl;
        private Label lblWelcome;
        private Label label3;
    }
}