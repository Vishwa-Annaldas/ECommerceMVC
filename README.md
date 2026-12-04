# Shop Cart — ASP.NET MVC5 + EF6 E-Commerce CRUD Demo

ECommerce is a MVC dot net project. In this project we can manage products and their categories.
It has required features to create a shopping cart application with checkin and checkout features. 


A complete CRUD e-commerce sample built with **ASP.NET MVC 5**, **Entity Framework 6 (Code First)**,
**Razor views**, **jQuery**, **Bootstrap 3**, and **SCSS/Sass**.

## Features

- **Storefront** (`/` or `/Home`) — browse products, filter by category, search, add items to a
  session-based shopping cart, and check out.
- **Products CRUD** (`/Products`) — create, read, update, delete products with category selection,
  price/stock validation, search and category filtering.
- **Categories CRUD** (`/Categories`) — create, read, update, delete product categories.
- **Customers CRUD** (`/Customers`) — create, read, update, delete customer records.
- **Cart / Checkout** (`/Cart`) — add/update/remove items, view totals, and place a demo order.
- EF6 **Code First Migrations** with automatic migrations enabled and seed data
  (`Migrations/Configuration.cs`) that creates sample categories and products on first run.
- Responsive Bootstrap 3 UI with a custom SCSS design system (`Content/scss`) already **compiled**
  to `Content/site.css`, so no build tooling is required to run the project as-is.
- Client + server-side validation via Data Annotations and jQuery Unobtrusive Validation.

## Requirements

- Visual Studio 2019 or later (or VS 2022) with the **ASP.NET and web development** workload.
- .NET Framework 4.7.2.
- SQL Server LocalDB (installed with Visual Studio) or a full SQL Server instance.

## Getting Started

1. **Extract** this zip and open `ECommerceMVC.sln` in Visual Studio.
2. **Restore NuGet packages**: right-click the solution → *Restore NuGet Packages*
   (or it will happen automatically on build). All required packages are listed in
   `ECommerceMVC/packages.config`.
3. **Connection string**: the default connection string in `Web.config` points to LocalDB:
   ```xml
   <add name="ECommerceDbContext"
        connectionString="Data Source=(LocalDb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\ECommerceDb.mdf;Initial Catalog=ECommerceDb;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```
   Update this if you want to use a different SQL Server instance.
4. **Run** (F5). On first run, EF6 will automatically create the database and seed it with
   sample categories and products (see `Migrations/Configuration.cs`).
5. Browse to `/` for the storefront, or `/Products`, `/Categories`, `/Customers` for the admin CRUD
   screens.

## Project Structure

```
ECommerceMVC/
├── ECommerceMVC.sln
└── ECommerceMVC/
    ├── App_Start/            Route, Bundle and Filter configuration
    ├── Content/               CSS, compiled site.css, and scss/ source files
    ├── Controllers/           Home, Products, Categories, Customers, Cart controllers
    ├── Migrations/            EF6 Code First Migrations + seed data
    ├── Models/                Product, Category, Customer, CartItem, ECommerceDbContext
    ├── Scripts/                jQuery, Bootstrap, validation libraries + site.js
    └── Views/                  Razor views (Home, Products, Categories, Customers, Cart, Shared)
```

## Working with SCSS

Edit the source files in `Content/scss/` (`_variables.scss`, `_mixins.scss`, `site.scss`) and
recompile with the Sass CLI or a Visual Studio Sass compiler extension (e.g. "Web Compiler" or
"Sass Compiler"), outputting to `Content/site.css`:

```bash
npm install -g sass
sass Content/scss/site.scss Content/site.css --style=expanded
```

A compiled `Content/site.css` is already included, so this step is optional unless you change
the styles.

## Notes

- Product images use a placeholder image service when no `ImageUrl` is set on a product, so the
  UI works without you needing to supply real images. Feel free to add your own images under
  `Content/images/` and set the `ImageUrl` field (e.g. `/Content/images/myproduct.jpg`).
- The shopping cart is stored in **Session** for simplicity (no `Order` table). Extend the
  `Cart/Checkout` POST action in `CartController.cs` to persist real orders if needed.
- Automatic Migrations are enabled (`AutomaticMigrationsEnabled = true` in
  `Migrations/Configuration.cs`), so schema changes to the models will be applied automatically
  when you run the app. For production use, consider switching to explicit migrations
  (`Add-Migration`, `Update-Database` in the Package Manager Console).
