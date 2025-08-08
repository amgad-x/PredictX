using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Helpers;

namespace WindowsFormsApp1
{
    public partial class Settings : UserControl
    {
        public Settings()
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

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            string current = txtCurrentPassword.Text;
            string neu = txtNewPassword.Text;

            string currentHash = PasswordHelper.HashPassword(current);

            if (currentHash != Session.CurrentUser.PasswordHash)
            {
                MessageBox.Show("Aktuelles Passwort ist falsch.");
                return;
            }

            string newHash = PasswordHelper.HashPassword(neu);
            bool erfolg = UserRepository.ChangePassword(Session.CurrentUser.Id, newHash);

            if (erfolg)
            {
                MessageBox.Show("Passwort wurde geändert.");
                Session.CurrentUser.PasswordHash = newHash;
            }
            else
            {
                MessageBox.Show("Fehler beim Ändern des Passworts.");
            }
        }

        private void BtnDeleteAcc_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Möchtest du dein Konto wirklich löschen?", "Bestätigung", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                bool erfolg = UserRepository.DeleteAcc(Session.CurrentUser.Id);

                if (erfolg)
                {
                    MessageBox.Show("Konto gelöscht. Das Programm wird geschlossen.");
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("Fehler beim Löschen.");
                }
            }
        }
    }
}
