using ECommerceMVC.Models;
using Moq;
using System.Collections.Generic;
using System.Data.Entity;

namespace Test.TestHelpers
{
    internal class TestECommerceDbContext : ECommerceDbContext
    {
        public TestECommerceDbContext(List<Category> categories = null, List<Product> products = null, List<Customer> customers = null)
        {
            categories = categories ?? new List<Category>();
            products = products ?? new List<Product>();
            customers = customers ?? new List<Customer>();

            var catSet = MockDbSetFactory.Create(categories);
            var prodSet = MockDbSetFactory.Create(products);
            var custSet = MockDbSetFactory.Create(customers);

            this.Categories = catSet.Object;
            this.Products = prodSet.Object;
            this.Customers = custSet.Object;
        }
    }
}
