using System;

namespace SecureUserApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                User user = new User();
                user.Register("admin", "password123");

                Logger.Log("User registered successfully");

                bool result = user.Authenticate("password123");
                Console.WriteLine(result ? "Login Successful" : "Login Failed");

                EncryptionService enc = new EncryptionService();
                string encrypted = enc.Encrypt("Sensitive Data");
                string decrypted = enc.Decrypt(encrypted);

                Console.WriteLine($"Encrypted: {encrypted}");
                Console.WriteLine($"Decrypted: {decrypted}");
            }
            catch (Exception ex)
            {
                Logger.Log("Error: " + ex.Message);
                Console.WriteLine("An error occurred. Please try again.");
            }
        }
    }
}
