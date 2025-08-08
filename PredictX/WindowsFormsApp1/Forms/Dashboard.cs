using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Forms;

namespace WindowsFormsApp1
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void LoadUserControl(UserControl uc)
        {
            userControl11.Hide();
            userControl21.Hide();
            userControl31.Hide();
            watchlistControl.Hide(); // NEU: auch die Watchlist ausblenden
        }

        private void BtnShow1_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl11);
            userControl11.Show();
            userControl11.BringToFront();
        }

        

        private void BtnShow2_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl21);
            userControl21.BringToFront();
            userControl21.Show();
            userControl11.Hide();
            userControl31.Hide();

        }

        private void BtnShow3_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl31);
            userControl31.Show();
            userControl31.BringToFront();
        }

        private void BtnHistorie_Click(object sender, EventArgs e)
        {
            LoadUserControl(watchlistControl); // NEU
            watchlistControl.Show();
            watchlistControl.BringToFront();
        }

        public void ShowDashboard()
        {
            userControl11.Hide();
            userControl21.Hide();
            userControl31.Hide();
            watchlistControl.Hide(); // NEU

            panel1.Show();
            panel2.Show();
        }

        private void Panel2_Paint(object sender, PaintEventArgs e)
        {
            // Aktuell keine spezielle Logik nötig
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void PanelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void UserControl31_Load(object sender, EventArgs e)
        {

        }

        private void UserControl11_Load(object sender, EventArgs e)
        {

        }

        private void UserControl21_Load(object sender, EventArgs e)
        {

        }

        private void WatchlistControl_Load(object sender, EventArgs e)
        {

        }

        private void userControl31_Load(object sender, EventArgs e)
        {

        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void userControl21_Load(object sender, EventArgs e)
        {

        }

        private void watchlistControl_Load(object sender, EventArgs e)
        {

        }
    }
}
