using Microsoft.VisualStudio.TestTools.UnitTesting;
using SecureUserApp;

namespace SecureUserApp.Tests
{
    [TestClass]
    public class EncryptionTests
    {
        [TestMethod]
        public void EncryptDecrypt_ShouldReturnOriginalText()
        {
            EncryptionService enc = new EncryptionService();
            string original = "Hello";

            string encrypted = enc.Encrypt(original);
            string decrypted = enc.Decrypt(encrypted);

            Assert.AreEqual(original, decrypted);
        }
    }
}
