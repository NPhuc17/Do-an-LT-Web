using Microsoft.VisualStudio.TestTools.UnitTesting;
using nhom10_CosmeticsShop.DBContext;
using Moq;
using System.Data;
using System.Data.SqlClient;

namespace nhom10_CosmeticsShop.Tests.DBContext
{
    [TestClass]
    public class UserDBTests
    {
        private UserDB _userDb;
        private Mock<IDbConnection> _mockConnection;
        private Mock<IDbCommand> _mockCommand;
        private Mock<IDataReader> _mockReader;

        [TestInitialize]
        public void Setup()
        {
            _mockConnection = new Mock<IDbConnection>();
            _mockCommand = new Mock<IDbCommand>();
            _mockReader = new Mock<IDataReader>();

            _mockConnection.Setup(c => c.CreateCommand()).Returns(_mockCommand.Object);
            _mockCommand.Setup(c => c.ExecuteReader()).Returns(_mockReader.Object);
            
            _userDb = new UserDB();
        }

        [TestMethod]
        public void Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            string email = "test@example.com";
            string password = "password123";

            _mockReader.Setup(r => r.Read()).Returns(true);
            _mockReader.Setup(r => r["Id"]).Returns(1);
            _mockReader.Setup(r => r["Email"]).Returns(email);
            _mockReader.Setup(r => r["Role"]).Returns("User");

            // Act
            var result = _userDb.Login(email, password);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual(email, result.Email);
            Assert.AreEqual("User", result.Role);
        }

        [TestMethod]
        public void Login_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            string email = "wrong@example.com";
            string password = "wrongpassword";

            _mockReader.Setup(r => r.Read()).Returns(false);

            // Act
            var result = _userDb.Login(email, password);

            // Assert
            Assert.IsNull(result);
        }
    }
}