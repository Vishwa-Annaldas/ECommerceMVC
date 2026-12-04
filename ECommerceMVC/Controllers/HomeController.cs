using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Models;

namespace ECommerceMVC.Controllers
{
    public class HomeController : Controller
    {
        private ECommerceDbContext db = new ECommerceDbContext();

        // Constructor for tests to inject a mock/test context
        public HomeController() { }
        public HomeController(ECommerceDbContext context)
        {
            db = context;
        }

        // GET: Home / Storefront
        public async Task<ActionResult> Index(int? categoryId, string searchTerm)
        {
            var products = db.Products.Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                products = products.Where(p => p.Name.Contains(searchTerm));
            }

            ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = searchTerm;

            return View(await products.OrderByDescending(p => p.CreatedDate).ToListAsync());
        }

        public ActionResult About()
        {
            ViewBag.Message = "About this ASP.NET MVC5 + EF6 e-commerce demo application for Bruntwork Client Review.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact us.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
