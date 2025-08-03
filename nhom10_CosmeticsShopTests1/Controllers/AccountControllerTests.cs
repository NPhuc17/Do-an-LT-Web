using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using nhom10_CosmeticsShop.Controllers;
using nhom10_CosmeticsShop.DBContext;
using nhom10_CosmeticsShop.Models;
using Moq;
using System.Web.Mvc;

namespace nhom10_CosmeticsShop.Controllers.Tests
{
    [TestClass]
    public class AccountControllerTests
    {
        private Mock<UserDB> mockUserDB;
        private Mock<RoleDB> mockRoleDB;
        private AccountController controller;

        [TestInitialize]
        public void Setup()
        {
            mockUserDB = new Mock<UserDB>();
            mockRoleDB = new Mock<RoleDB>();
            controller = new AccountController();

            // Gán session giả
            var sessionMock = new Mock<HttpSessionStateBase>();
            var contextMock = new Mock<HttpContextBase>();
            contextMock.Setup(c => c.Session).Returns(sessionMock.Object);
            controller.ControllerContext = new ControllerContext(contextMock.Object, new System.Web.Routing.RouteData(), controller);
        }

        [TestMethod]
        public void Login_ValidCredentials_ReturnsRedirectToHome()
        {
            // Arrange
            var user = new User { Id = 1, Email = "test@example.com", Password = "123", UserName = "test" };
            mockUserDB.Setup(x => x.GetUsers()).Returns(new List<User> { user });
            mockRoleDB.Setup(x => x.IsInRole(1, "Admin")).Returns(false);

            // Act
            var result = controller.Login(user) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.RouteValues["action"]);
            Assert.AreEqual("Home", result.RouteValues["controller"]);
        }

        [TestMethod]
        public void Login_WrongPassword_ReturnsViewWithError()
        {
            // Arrange
            var user = new User { Id = 1, Email = "test@example.com", Password = "123", UserName = "test" };
            mockUserDB.Setup(x => x.GetUsers()).Returns(new List<User> { user });

            var wrongLogin = new User { Email = "test@example.com", Password = "wrong" };

            // Act
            var result = controller.Login(wrongLogin) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Wrong email or password", controller.ViewBag.Notification);
        }

        [TestMethod]
        public void Login_EmailNotFound_ReturnsViewWithError()
        {
            // Arrange
            mockUserDB.Setup(x => x.GetUsers()).Returns(new List<User>());

            var login = new User { Email = "unknown@example.com", Password = "123" };

            // Act
            var result = controller.Login(login) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Wrong email or password", controller.ViewBag.Notification);
        }

        [TestMethod]
        public void Login_AdminUser_RedirectsToAdminArea()
        {
            // Arrange
            var adminUser = new User { Id = 2, Email = "admin@example.com", Password = "admin123", UserName = "admin" };
            mockUserDB.Setup(x => x.GetUsers()).Returns(new List<User> { adminUser });
            mockRoleDB.Setup(x => x.IsInRole(2, "Admin")).Returns(true);

            // Act
            var result = controller.Login(adminUser) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Admin", result.RouteValues["area"]);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        [TestMethod]
        public void Login_NullInput_ReturnsView()
        {
            // Act
            var result = controller.Login(null) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
        }
    }
}