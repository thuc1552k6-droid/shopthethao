using Microsoft.AspNet.Identity;
using shopthethao.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;
using System.Data.Entity;

namespace shopthethao.Controllers
{
    public class CheckoutController : Controller
    {
        private const string CART_KEY = "CART";
        private ApplicationDbContext db = new ApplicationDbContext();

        private List<CartItem> GetCart() => Session[CART_KEY] as List<CartItem> ?? new List<CartItem>();

        // GET: /Checkout
        [Authorize] // bắt buộc login ngay khi vào trang checkout
        public ActionResult Index()
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            var vm = new CheckoutVM();
            vm.Items = cart;
            vm.SubTotal = cart.Sum(x => x.Price * x.Quantity);
            vm.ShippingFee = CalculateShippingFee("Standard"); // default
            // Nếu user đã login, bạn có thể lấy thông tin user để pre-fill
            var uid = User.Identity.GetUserId();
            if (!string.IsNullOrEmpty(uid))
            {
                // giả sử bạn có bảng user/profile để lấy tên, phone, address
                // var profile = db.Users.Find(uid); ...
            }
            return View(vm);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult PlaceOrder(CheckoutVM model)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            // Server compute lại
            model.Items = cart;
            model.SubTotal = cart.Sum(x => x.Price * x.Quantity);
            model.ShippingFee = CalculateShippingFee(model.ShippingMethod ?? "Standard");

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            model.Discount = ValidateAndComputeDiscount(model.VoucherCode, model.SubTotal, model.ShippingFee);
            decimal finalTotal = model.SubTotal + model.ShippingFee - model.Discount;

            var userId = User.Identity.GetUserId();

            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    var order = new Order
                    {
                        UserId = userId,
                        CustomerName = model.CustomerName,
                        Phone = model.Phone,
                        ShippingAddress = model.ShippingAddress,
                        Email = model.Email,
                        VoucherCode = model.VoucherCode,
                        SubTotal = model.SubTotal,
                        ShippingFee = model.ShippingFee,
                        Discount = model.Discount,
                        Total = finalTotal,
                        ShippingMethod = model.ShippingMethod,
                        PaymentMethod = model.PaymentMethod,
                        CreatedAt = DateTime.UtcNow,
                        Status = OrderStatus.New
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var it in cart)
                    {
                        var oi = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = it.ProductId,
                            UnitPrice = it.Price,
                            Quantity = it.Quantity,
                            Color = it.Color,
                            Size = it.Size,
                            ProductName = it.Name
                        };
                        db.OrderItems.Add(oi);
                    }

                    db.OrderStatusHistories.Add(new OrderStatusHistory
                    {
                        OrderId = order.Id,
                        Status = OrderStatus.New,
                        CreatedAt = DateTime.UtcNow,
                        Note = "Đơn hàng được tạo"
                    });

                    db.SaveChanges();
                    tx.Commit();

                    Session[CART_KEY] = new List<CartItem>();

                    // payment flows
                    var pm = (order.PaymentMethod ?? "COD").ToLowerInvariant();
                    if (pm == "momo")
                        return RedirectToAction("PayWithMoMo", "Payments", new { orderId = order.Id });
                    if (pm == "zalopay" || pm == "zalo")
                        return RedirectToAction("PayWithZalo", "Payments", new { orderId = order.Id });
                    if (pm == "card")
                        return RedirectToAction("PayWithCard", "Payments", new { orderId = order.Id });

                    TempData["toast"] = "Đặt hàng thành công!";
                    return RedirectToAction("Success", new { id = order.Id });
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    // Log: ex.Message
                    ModelState.AddModelError("", "Có lỗi khi tạo đơn hàng. Vui lòng thử lại hoặc liên hệ quản trị.");
                    return View("Index", model);
                }
            }
        }

        public ActionResult Success(int? id)
        {
            if (id == null) return View();
            var order = db.Orders
                          .Include(o => o.Items.Select(i => i.Product))
                          .Include(o => o.StatusHistories)
                          .FirstOrDefault(o => o.Id == id);
            if (order == null) return View();
            return View(order);
        }

        #region Helpers

        private decimal CalculateShippingFee(string shippingMethod)
        {
            if (string.IsNullOrEmpty(shippingMethod)) shippingMethod = "Standard";
            switch (shippingMethod)
            {
                case "Fast":
                    return 30000m;
                default:
                    return 15000m;
            }
        }

        private decimal ValidateAndComputeDiscount(string code, decimal subtotal, decimal shippingFee)
        {
            if (string.IsNullOrEmpty(code)) return 0m;

            if (code.Equals("SALE10", StringComparison.OrdinalIgnoreCase))
                return Math.Round(subtotal * 0.10m, 0);
            if (code.Equals("FREESHIP", StringComparison.OrdinalIgnoreCase))
                return shippingFee;

            return 0m;
        }

        #endregion
    }
}
