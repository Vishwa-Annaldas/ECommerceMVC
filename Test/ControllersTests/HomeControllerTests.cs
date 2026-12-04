using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Controllers;
using ECommerceMVC.Models;
using Test.TestHelpers;
using Xunit;

namespace Test.ControllersTests
{
    public class HomeControllerTests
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
            var controller = new HomeController(context);

            //var result = await controller.Index(null, null) as ViewResult;
            var result = await controller.Index(1, "") as ViewResult;

            Assert.NotNull(result);
            var model = result.Model as System.Collections.Generic.List<Product>;
            Assert.Equal(2, model.Count);
        }
    }
}
