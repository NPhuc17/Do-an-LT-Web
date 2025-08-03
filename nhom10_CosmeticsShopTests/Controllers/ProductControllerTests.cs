using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using nhom10_CosmeticsShop.Controllers;
using nhom10_CosmeticsShop.DBContext;
using nhom10_CosmeticsShop.Models;
using nhom10_CosmeticsShop.DBContext;

namespace nhom10_CosmeticsShop.Controllers.Tests
{
    //[TestClass()]
    //public class ProductControllerTests
    //{
    //    [TestMethod()]
    //    public void ProductControllerTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void ShopTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void DetailTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void DiscountProductTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void DeleteTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void CreateDiscountTest()
    //    {
    //        Assert.Fail();
    //    }

    //    [TestMethod()]
    //    public void DeleteDiscountTest()
    //    {
    //        Assert.Fail();
    //    }
    //}




    [TestClass]
    public class ProductControllerTests
    {
        private Mock<ProductDB> _mockProductDb;
        private ProductController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockProductDb = new Mock<ProductDB>();
            _controller = new ProductController(_mockProductDb.Object);
        }

        [TestMethod]
        public void Index_ReturnsViewWithProducts()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product" }
        };
            _mockProductDb.Setup(db => db.GetAllProducts()).Returns(products);

            // Act
            var result = _controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<Product>));
        }
    }
}