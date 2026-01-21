using Microsoft.VisualStudio.TestTools.UnitTesting;
using SecureUserApp;

namespace SecureUserApp.Tests
{
    [TestClass]
    public class UserTests
    {
        [TestMethod]
        public void Register_ShouldHashPassword()
        {
            User user = new User();
            user.Register("test", "123");

            Assert.IsNotNull(user.HashedPassword);
            Assert.AreNotEqual("123", user.HashedPassword);
        }

        [TestMethod]
        public void Authenticate_ShouldReturnTrue_ForCorrectPassword()
        {
            User user = new User();
            user.Register("test", "123");

            Assert.IsTrue(user.Authenticate("123"));
        }
    }
}
