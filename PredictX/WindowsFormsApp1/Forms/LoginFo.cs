using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Helpers;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Forms
{
    public partial class LoginFo: Form
    {
        public LoginFo()
        {
            InitializeComponent();
        }

        private void LoginFo_Load(object sender, EventArgs e)
        {

        }

        private AuthService _auth = new AuthService();

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            string passwordHash = PasswordHelper.HashPassword(password);
            User user = _auth.Login(email, passwordHash);

            if (user != null)
            {
                Session.CurrentUser = user;
                MessageBox.Show($"Willkommen {user.Username}!");
                Dashboard dash = new Dashboard();
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Ungültige E-Mail oder Passwort.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            RegisterFo Reg = new RegisterFo();
            Reg.Show();
            this.Hide();
        }
    }
}
