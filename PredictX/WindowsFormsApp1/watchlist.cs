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
    public partial class watchlist : UserControl
    {
        public watchlist()
        {
            InitializeComponent();
        }

        
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            this.Hide();


            var parentForm = this.FindForm() as Dashboard;
            if (parentForm != null)
            {
                parentForm.ShowDashboard();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
