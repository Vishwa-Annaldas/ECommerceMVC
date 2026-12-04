using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Controllers;
using ECommerceMVC.Models;
using Test.TestHelpers;
using Xunit;
using System.Collections.Generic;

namespace Test.ControllersTests
{
    public class CustomersControllerTests
    {
        [Fact]
        public async Task Index_ReturnsView_WithCustomers()
        {
            var customers = new List<Customer>
            {
                new Customer { CustomerId = 1, FullName = "A" },
                new Customer { CustomerId = 2, FullName = "B" }
            };
            var context = new TestECommerceDbContext(customers: customers);
            var controller = new CustomersController(context);

            var result = await controller.Index() as ViewResult;

            Assert.NotNull(result);
            var model = result.Model as System.Collections.Generic.List<Customer>;
            Assert.Equal(2, model.Count);
        }

        [Fact]
        public async Task Details_NullId_ReturnsBadRequest()
        {
            var context = new TestECommerceDbContext();
            var controller = new CustomersController(context);

            var result = await controller.Details(null);

            Assert.IsType<HttpStatusCodeResult>(result);
        }
    }
}
