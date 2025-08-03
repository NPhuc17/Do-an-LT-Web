using Microsoft.VisualStudio.TestTools.UnitTesting;
using nhom10_CosmeticsShop.Controllers;
using nhom10_CosmeticsShop.DBContext;
using nhom10_CosmeticsShop.ViewModel;
using Moq;
using System.Web;
using Microsoft.AspNetCore.Mvc;


namespace nhom10_CosmeticsShop.Tests.Controllers
{
    [TestClass]
    public class AccountControllerTests
    {
        private Mock<UserDB> _mockUserDb;
        private AccountController _controller;
        private Mock<ControllerContext> _controllerContext;
        private Mock<HttpSessionStateBase> _session;

        [TestInitialize]
        public void Setup()
        {
            _mockUserDb = new Mock<UserDB>();
            _controller = new AccountController(_mockUserDb.Object);

            // Mock Session
            _session = new Mock<HttpSessionStateBase>();
            _controllerContext = new Mock<ControllerContext>();
            _controllerContext.Setup(p => p.HttpContext.Session).Returns(_session.Object);
            _controller.ControllerContext = _controllerContext.Object;
        }

        [TestMethod]
        public void Login_ValidCredentials_RedirectsToHome()
        {
            // Arrange
            var loginModel = new LoginVM
            {
                Email = "test@example.com",
                Password = "password123"
            };

            var user = new User
            {
                Id = 1,
                Email = "test@example.com",
                Role = "User"
            };

            _mockUserDb.Setup(db => db.Login(loginModel.Email, loginModel.Password))
                      .Returns(user);

            // Act
            var result = _controller.Login(loginModel) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
            Assert.AreEqual("Home", result.RouteValues["controller"]);
            _session.Verify(s => s["User"], Times.Once);
        }

        [TestMethod]
        public void Login_InvalidCredentials_ReturnsViewWithError()
        {
            // Arrange
            var loginModel = new LoginVM
            {
                Email = "wrong@example.com",
                Password = "wrongpassword"
            };

            _mockUserDb.Setup(db => db.Login(loginModel.Email, loginModel.Password))
                      .Returns((User)null);

            // Act
            var result = _controller.Login(loginModel) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(_controller.ModelState.IsValid);
            Assert.IsTrue(_controller.ModelState.ContainsKey(""));
        }

        [TestMethod]
        public void Login_EmptyCredentials_ReturnsViewWithModelError()
        {
            // Arrange
            var loginModel = new LoginVM
            {
                Email = "",
                Password = ""
            };

            _controller.ModelState.AddModelError("Email", "Email is required");
            _controller.ModelState.AddModelError("Password", "Password is required");

            // Act
            var result = _controller.Login(loginModel) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(_controller.ModelState.IsValid);
            Assert.AreEqual(2, _controller.ModelState.Count);
        }
    }
}