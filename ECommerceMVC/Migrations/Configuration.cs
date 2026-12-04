namespace ECommerceMVC.Migrations
{
    using ECommerceMVC.Models;
    using System;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ECommerceMVC.Models.ECommerceDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            
        }

        protected override void Seed(ECommerceMVC.Models.ECommerceDbContext context)
        {
            // Seed Categories
            var electronics = new Category { Name = "Electronics", Description = "Phones, laptops, gadgets and accessories" };
            var clothing = new Category { Name = "Clothing", Description = "Men's and women's apparel" };
            var books = new Category { Name = "Books", Description = "Fiction, non-fiction and educational books" };
            var home = new Category { Name = "Home & Kitchen", Description = "Furniture, appliances and kitchenware" };

            if (!context.Categories.Any())
            {
                context.Categories.AddOrUpdate(c => c.Name, electronics, clothing, books, home);
                context.SaveChanges();
            }

            if (!context.Products.Any())
            {
                var electronicsId = context.Categories.Single(c => c.Name == "Electronics").CategoryId;
                var clothingId = context.Categories.Single(c => c.Name == "Clothing").CategoryId;
                var booksId = context.Categories.Single(c => c.Name == "Books").CategoryId;
                var homeId = context.Categories.Single(c => c.Name == "Home & Kitchen").CategoryId;

                context.Products.AddOrUpdate(p => p.Name,
                    new Product { Name = "Wireless Headphones", Description = "Over-ear Bluetooth headphones with noise cancellation.", Price = 59.99m, Stock = 120, ImageUrl = "/Content/images/headphones.jpg", CategoryId = electronicsId, CreatedDate = DateTime.Now },
                    new Product { Name = "Smartphone 128GB", Description = "6.5-inch display, 128GB storage, dual camera.", Price = 299.99m, Stock = 45, ImageUrl = "/Content/images/phone.jpg", CategoryId = electronicsId, CreatedDate = DateTime.Now },
                    new Product { Name = "Men's Cotton T-Shirt", Description = "100% cotton, available in multiple colors.", Price = 14.99m, Stock = 300, ImageUrl = "/Content/images/tshirt.jpg", CategoryId = clothingId, CreatedDate = DateTime.Now },
                    new Product { Name = "Women's Denim Jacket", Description = "Classic fit denim jacket.", Price = 49.99m, Stock = 80, ImageUrl = "/Content/images/jacket.jpg", CategoryId = clothingId, CreatedDate = DateTime.Now },
                    new Product { Name = "The Pragmatic Programmer", Description = "A must-read book for software developers.", Price = 34.99m, Stock = 60, ImageUrl = "/Content/images/book1.jpg", CategoryId = booksId, CreatedDate = DateTime.Now },
                    new Product { Name = "Non-Stick Frying Pan", Description = "28cm non-stick frying pan, dishwasher safe.", Price = 22.50m, Stock = 150, ImageUrl = "/Content/images/pan.jpg", CategoryId = homeId, CreatedDate = DateTime.Now }
                );
                context.SaveChanges();
            }
        }
    }
}
