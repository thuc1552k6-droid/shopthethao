using System.Web.Mvc;
using shopthethao.Models;
using System.Linq;
using System.Data.Entity;

namespace shopthethao.Controllers
{
    public class PaymentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Demo redirect to MoMo integration page
        public ActionResult PayWithMoMo(int orderId)
        {
            var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == orderId);
            if (order == null) return HttpNotFound();
            // TODO: build MoMo request and redirect to gateway
            ViewBag.Message = "Demo: Chuyển sang trang MoMo (chưa tích hợp).";
            return View("PaymentDemo", order);
        }

        public ActionResult PayWithZalo(int orderId)
        {
            var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == orderId);
            if (order == null) return HttpNotFound();
            ViewBag.Message = "Demo: Chuyển sang trang ZaloPay (chưa tích hợp).";
            return View("PaymentDemo", order);
        }

        public ActionResult PayWithCard(int orderId)
        {
            var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == orderId);
            if (order == null) return HttpNotFound();
            ViewBag.Message = "Demo: Thanh toán thẻ (hãy tích hợp Stripe/PayPal/… nếu cần).";
            return View("PaymentDemo", order);
        }
    }
}
