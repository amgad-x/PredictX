using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Models
{
    public class User
    {
        public int Id { get; set; }               // Eindeutige ID aus der Datenbank
        public string Username { get; set; }      // Benutzername
        public string Email { get; set; }
        public string PasswordHash { get; set; }  // Passwort (gehashed, nicht im Klartext!)
        public DateTime CreatedAt { get; set; }   // Registrierungsdatum
        public bool IsActive { get; set; }
    }
}
