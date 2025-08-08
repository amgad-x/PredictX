using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Forms
{
    public partial class RegisterFo: Form
    {
        public RegisterFo()
        {
            InitializeComponent();
        }

        private AuthService _auth = new AuthService();

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (_auth.Register(username, password))
                MessageBox.Show("Registrierung erfolgreich!");
            else
                MessageBox.Show("Benutzername existiert bereits.");
        }
    }
}
