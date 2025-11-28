using shopthethao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace shopthethao.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "CART";
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        private List<CartItem> GetCart()
        {
            var cart = Session[CART_KEY] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session[CART_KEY] = cart;
            }
            return cart;
        }

        // GET: /Cart
        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);
            return View(cart);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int id, int quantity = 1, string color = null, string size = null)
        {
            // server-side validation: id must be valid, and if product has size options, require size
            var p = db.Products.Find(id);
            if (p == null || !p.IsActive) return HttpNotFound();

            // optional server-side require size if product category implies clothing (you can tighten this)
            bool productHasSizes = !string.IsNullOrWhiteSpace(p.SizeOptions) || (p.Category != null &&
                (p.Category.Name.ToLower().Contains("quần") || p.Category.Name.ToLower().Contains("áo")));
            if (productHasSizes && string.IsNullOrWhiteSpace(size))
            {
                // return to details with a message
                TempData["error"] = "Vui lòng chọn size trước khi thêm vào giỏ.";
                return RedirectToAction("Details", "Products", new { id = id });
            }

            var cart = GetCart();

            var existed = cart.FirstOrDefault(x =>
                x.ProductId == id &&
                string.Equals((x.Color ?? ""), (color ?? ""), StringComparison.OrdinalIgnoreCase) &&
                string.Equals((x.Size ?? ""), (size ?? ""), StringComparison.OrdinalIgnoreCase)
            );

            if (existed == null)
            {
                var image = (p.ImageUrl ?? "")
                    .Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).FirstOrDefault() ?? "/Content/no-image.png";

                cart.Add(new CartItem
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    Image = image,
                    Price = p.Price,
                    Quantity = Math.Max(1, quantity),
                    Color = color ?? "",
                    Size = size ?? ""
                });
            }
            else
            {
                existed.Quantity += Math.Max(1, quantity);
            }

            Session[CART_KEY] = cart;
            TempData["toast"] = "Đã thêm sản phẩm vào giỏ hàng";
            return RedirectToAction("Index");
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                if (quantity <= 0) cart.Remove(item);
                else item.Quantity = quantity;
            }
            Session[CART_KEY] = cart;
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductId == id);
            Session[CART_KEY] = cart;
            return RedirectToAction("Index");
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clear()
        {
            Session[CART_KEY] = new List<CartItem>();
            return RedirectToAction("Index");
        }

        // GET: /Cart/Count
        public ActionResult Count()
        {
            var cart = GetCart();
            var count = cart.Sum(x => x.Quantity);
            return Content(count.ToString());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddAndCheckout(int id, int quantity = 1, string color = null, string size = null)
        {
            // copy logic từ Add
            var p = db.Products.Find(id);
            if (p == null || !p.IsActive) return HttpNotFound();

            var cart = GetCart();
            var existed = cart.FirstOrDefault(x => x.ProductId == id && (x.Color ?? "") == (color ?? "") && (x.Size ?? "") == (size ?? ""));
            if (existed == null)
            {
                var image = (p.ImageUrl ?? "").Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).FirstOrDefault() ?? "/Content/no-image.png";
                cart.Add(new CartItem { ProductId = p.Id, Name = p.Name, Image = image, Price = p.Price, Quantity = Math.Max(1, quantity), Color = color ?? "", Size = size ?? "" });
            }
            else existed.Quantity += Math.Max(1, quantity);

            Session[CART_KEY] = cart;
            return RedirectToAction("Index", "Checkout");
        }

    }
}
