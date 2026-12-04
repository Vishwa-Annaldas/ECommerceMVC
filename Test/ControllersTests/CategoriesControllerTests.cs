using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Controllers;
using ECommerceMVC.Models;
using Test.TestHelpers;
using Xunit;
using System.Collections.Generic;

namespace Test.ControllersTests
{
    public class CategoriesControllerTests
    {
        [Fact]
        public async Task Index_ReturnsView_WithCategories()
        {
            var categories = new List<Category>
            {
                new Category { CategoryId = 1, Name = "C1" },
                new Category { CategoryId = 2, Name = "C2" }
            };
            var context = new TestECommerceDbContext(categories: categories);
            var controller = new CategoriesController(context);

            var result = await controller.Index() as ViewResult;

            Assert.NotNull(result);
            var model = result.Model as System.Collections.Generic.List<Category>;
            Assert.Equal(2, model.Count);
        }

        [Fact]
        public async Task Details_NullId_ReturnsBadRequest()
        {
            var context = new TestECommerceDbContext();
            var controller = new CategoriesController(context);

            var result = await controller.Details(null);

            Assert.IsType<HttpStatusCodeResult>(result);
        }
    }
}
