using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Controllers;
using ECommerceMVC.Models;
using Test.TestHelpers;
using Xunit;
using System.Collections.Generic;

namespace Test.ControllersTests
{
    public class ProductsControllerTests
    {
        [Fact]
        public async Task Index_ReturnsView_WithProducts()
        {
            var products = new List<Product>
            {
                new Product { ProductId = 1, Name = "P1" },
                new Product { ProductId = 2, Name = "P2" }
            };
            var context = new TestECommerceDbContext(products: products);
            var controller = new ProductsController(context);

            var result = await controller.Index(null, null) as ViewResult;

            Assert.NotNull(result);
            var model = result.Model as List<Product>;
            Assert.Equal(2, model.Count);
        }

        [Fact]
        public async Task Details_NullId_ReturnsBadRequest()
        {
            var context = new TestECommerceDbContext();
            var controller = new ProductsController(context);

            var result = await controller.Details(null);

            Assert.IsType<HttpStatusCodeResult>(result);
        }
    }
}
