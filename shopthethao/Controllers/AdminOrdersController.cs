using Microsoft.AspNet.Identity;
using shopthethao.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace shopthethao.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminOrders
        public ActionResult Index(string q, OrderStatus? status, int? page)
        {
            var orders = db.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                orders = orders.Where(o =>
                       o.RecipientName.Contains(q)
                    || o.RecipientPhone.Contains(q)
                    || o.UserId.Contains(q)
                );

                ViewBag.q = q;
            }

            if (status.HasValue)
            {
                orders = orders.Where(o => o.Status == status.Value);
                ViewBag.status = status.Value;
            }

            // simple paging (10 per page)
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var list = orders.Skip((pageNumber - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            ViewBag.Page = pageNumber;
            ViewBag.Total = orders.Count();

            return View(list);
        }

        // GET: AdminOrders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders
                .Include(o => o.Items)
                .Include(o => o.StatusHistories)
                .FirstOrDefault(o => o.Id == id.Value);

            if (order == null)
                return HttpNotFound();

            ViewBag.StatusList = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>();

            return View(order);
        }

        // POST: AdminOrders/ChangeStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeStatus(int id, OrderStatus newStatus, string note = "")
        {
            var order = db.Orders.Find(id);
            if (order == null)
                return HttpNotFound();

            var old = order.Status;

            if (old == newStatus)
            {
                TempData["Message"] = "Trạng thái không thay đổi.";
                return RedirectToAction("Details", new { id });
            }

            order.Status = newStatus;
            db.Entry(order).State = EntityState.Modified;

            db.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                FromStatus = old,
                ToStatus = newStatus,
                ChangedByUserId = User.Identity.GetUserId(),
                Note = note,
                ChangedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Status = newStatus   // giữ để tương thích DB cũ
            });

            db.SaveChanges();

            TempData["Message"] = $"Đã chuyển trạng thái từ {old} → {newStatus}.";
            return RedirectToAction("Details", new { id });
        }

        // POST: AdminOrders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id, string reason = "")
        {
            var order = db.Orders.Find(id);
            if (order == null)
                return HttpNotFound();

            var old = order.Status;
            order.Status = OrderStatus.Cancelled;

            db.Entry(order).State = EntityState.Modified;

            db.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                FromStatus = old,
                ToStatus = OrderStatus.Cancelled,
                ChangedByUserId = User.Identity.GetUserId(),
                Note = "Hủy: " + reason,
                ChangedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Cancelled
            });

            db.SaveChanges();

            TempData["Message"] = "Đơn hàng đã bị huỷ.";
            return RedirectToAction("Details", new { id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
