using System;
using System.Security.Cryptography;
using System.Text;

namespace SecureUserApp
{
    public class User
    {
        public string Username { get; set; }
        public string HashedPassword { get; set; }

        public void Register(string username, string password)
        {
            Username = username;
            HashedPassword = HashPassword(password);
        }

        public bool Authenticate(string password)
        {
            string hash = HashPassword(password);
            return HashedPassword == hash;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
