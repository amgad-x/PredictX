using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Helpers;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        public bool Register(string username, string password)
        {
            // Optional: Check if username or email already exists (if implemented)
            // For now, we will assume Email = Username for simplicity
            string email = username;

            string passwordHash = PasswordHelper.HashPassword(password);

            var existingUser = _userRepository.GetUserByEmailAndPassword(email, passwordHash);
            if (existingUser != null)
            {
                return false; // Benutzer existiert bereits
            }

            User newUser = new User
            {
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _userRepository.AddUser(newUser);
            return true;
        }
        public User Login(string email, string passwordHash)
        {
            return _userRepository.GetUserByEmailAndPassword(email, passwordHash);
        }
    }
}
