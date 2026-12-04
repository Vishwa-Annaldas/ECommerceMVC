using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ECommerceMVC.Controllers;
using ECommerceMVC.Models;
using Moq;
using Test.TestHelpers;
using Xunit;

namespace Test.ControllersTests
{
    public class CartControllerTests
    {
        private ControllerContext CreateControllerContextWithSession(IDictionary<string, object> sessionItems)
        {
            var mockSession = new Mock<HttpSessionStateBase>();
            mockSession.Setup(s => s[It.IsAny<string>()]).Returns((string key) => sessionItems.ContainsKey(key) ? sessionItems[key] : null);
            mockSession.SetupSet(s => s[It.IsAny<string>()] = It.IsAny<object>()).Callback<string, object>((key, val) => sessionItems[key] = val);

            var mockContext = new Mock<HttpContextBase>();
            mockContext.Setup(ctx => ctx.Session).Returns(mockSession.Object);

            return new ControllerContext { HttpContext = mockContext.Object };
        }

        [Fact]
        public async Task Add_ProductNotFound_ReturnsHttpNotFound()
        {
            var context = new TestECommerceDbContext();
            var controller = new CartController(context);
            controller.ControllerContext = CreateControllerContextWithSession(new Dictionary<string, object>());

            var result = await controller.Add(999, 1);

            Assert.IsType<HttpNotFoundResult>(result);
        }

        [Fact]
        public void UpdateQuantity_RemovesItem_WhenQuantityZero()
        {
            var products = new List<Product> { new Product { ProductId = 1, Name = "P1", Price = 10 } };
            var context = new TestECommerceDbContext(products: products);
            var controller = new CartController(context);

            var session = new Dictionary<string, object>();
            session["Cart"] = new List<CartItem> { new CartItem { ProductId = 1, Quantity = 2, Price = 10 } };
            controller.ControllerContext = CreateControllerContextWithSession(session);

            var result = controller.UpdateQuantity(1, 0);

            Assert.IsType<RedirectToRouteResult>(result);
            var cart = session["Cart"] as List<CartItem>;
            Assert.Empty(cart);
        }
    }
}
