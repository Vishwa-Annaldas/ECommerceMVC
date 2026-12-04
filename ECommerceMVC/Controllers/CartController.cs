using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using ECommerceMVC.Models;

namespace ECommerceMVC.Controllers
{
    public class CartController : Controller
    {
        private ECommerceDbContext db = new ECommerceDbContext();
        private const string CartSessionKey = "Cart";
        private const string CartSessionItemCount = "ItemCount";

        private List<CartItem> GetCart()
        {
            var cart = Session[CartSessionKey] as List<CartItem>;
            var cartItemCount = Session[CartSessionItemCount];

            if (cart == null)
            {
                cart = new List<CartItem>();
                Session[CartSessionKey] = cart;
                cartItemCount = "";
            }
            return cart;
        }

        // GET: Cart
        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.GrandTotal = cart.Sum(i => i.Total);
            return View(cart);
        }

        // POST: Cart/Add/5
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Add(int id, int quantity = 1)
        {
            var product = await db.Products.FindAsync(id);
            if (product == null)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Product not found." });
                }
                return HttpNotFound();
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(i => i.ProductId == id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            int cartCount = cart.Sum(i => i.Quantity);
            Session[CartSessionItemCount] = cartCount.ToString();

            // AJAX callers (the storefront "Add to Cart" buttons) get a JSON result so the
            // page can update the cart badge instantly, Amazon-style, without a full reload.
            if (Request.IsAjaxRequest())
            {
                return Json(new
                {
                    success = true,
                    message = product.Name + " added to cart.",
                    productName = product.Name,
                    cartCount = cartCount
                });
            }

            TempData["Success"] = product.Name + " added to cart.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Cart/GetCartCount - returns the current total item count (sum of quantities)
        // as JSON. Used by site.js to keep the navbar badge in sync.
        [HttpGet]
        public JsonResult GetCartCount()
        {
            var cart = GetCart();
            return Json(new { cartCount = cart.Sum(i => i.Quantity) }, JsonRequestBehavior.AllowGet);
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == id);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                Session[CartSessionItemCount] = cart.Sum(i => i.Quantity).ToString();
            }

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, cartCount = cart.Sum(i => i.Quantity), grandTotal = cart.Sum(i => i.Total).ToString("C") });
            }
            return RedirectToAction("Index");
        }

        // POST: Cart/Remove/5
        [HttpPost]
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                Session[CartSessionItemCount] = cart.Sum(i => i.Quantity).ToString();
            }

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, cartCount = cart.Sum(i => i.Quantity), grandTotal = cart.Sum(i => i.Total).ToString("C") });
            }
            return RedirectToAction("Index");
        }

        // POST: Cart/Clear
        [HttpPost]
        public ActionResult Clear()
        {
            Session[CartSessionKey] = new List<CartItem>();
            Session[CartSessionItemCount] = "";
            return RedirectToAction("Index");
        }

        // GET: Cart/Checkout
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }
            ViewBag.GrandTotal = cart.Sum(i => i.Total);
            return View(cart);
        }

        // POST: Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(Customer customer)
        {
            // In a real application, this would create an Order record.
            // For this demo, we simply clear the cart and show a confirmation.
            Session[CartSessionKey] = new List<CartItem>();
            Session[CartSessionItemCount] = "";
            TempData["Success"] = "Thank you, " + customer.FullName + "! Your order has been placed.";
            return RedirectToAction("Index", "Home");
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
