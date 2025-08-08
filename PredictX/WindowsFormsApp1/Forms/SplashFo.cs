using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1.Forms
{
    public partial class SplashFo: Form
    {
        public SplashFo()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label36_Click(object sender, EventArgs e)
        {

        }
        int startpoint = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            startpoint += 1;
            Myprogress.Value = startpoint;

            if (Myprogress.Value == 100)
            {
                startpoint += 1;
                Myprogress.Value = 0;
                timer1.Stop();
                LoginFo log = new LoginFo(); 
                log.Show();
                this.Hide();
            }
        }

        private void Myprogress_Click(object sender, EventArgs e)
        {
            timer1.Start();

        }
    }
}
