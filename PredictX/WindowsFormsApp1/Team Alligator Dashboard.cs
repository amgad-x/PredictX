using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            userControl41.Hide();
            watchlistControl.Hide(); // NEU: auch die Watchlist ausblenden
        }

        private void btnShow1_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl11);
            userControl11.Show();
            userControl11.BringToFront();
        }

        private void btnShow2_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl21);
            userControl21.Show();
            userControl21.BringToFront();
        }

        private void btnShow3_Click_Click(object sender, EventArgs e)
        {
            LoadUserControl(userControl31);
            userControl31.Show();
            userControl31.BringToFront();
        }

        private void btnHistorie_Click(object sender, EventArgs e)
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
            userControl41.Hide();
            watchlistControl.Hide(); // NEU

            panel1.Show();
            panel2.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Aktuell keine spezielle Logik nötig
        }
    }
}
