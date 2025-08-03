using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using nhom10_CosmeticsShop.DBContext;



namespace nhom10_CosmeticsShop.DBContext.Tests
{
    [TestClass()]
    public class CartDBTests
    {
        private Mock<DbContext> _mockContext;
        private CartDB _cartDb;

        [TestInitialize]
        public void Setup()
        {
            _mockContext = new Mock<DbContext>();
            _cartDb = new CartDB(_mockContext.Object);
        }

        [TestMethod]
        public void AddToCart_ValidProduct_ReturnsTrue()
        {
            // Arrange
            var cart = new Cart
            {
                ProductId = 1,
                Quantity = 1,
                UserId = "user1"
            };

            // Act
            var result = _cartDb.AddToCart(cart);

            // Assert
            Assert.IsTrue(result);
        }
    }
}