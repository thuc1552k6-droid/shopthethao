using Microsoft.AspNet.Identity;
using shopthethao.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

public class OrdersController : Controller
{
    private ApplicationDbContext db = new ApplicationDbContext();

    [Authorize]
    public ActionResult Index()
    {
        var uid = User.Identity.GetUserId();
        var orders = db.Orders
                       .Where(o => o.UserId == uid)
                       .OrderByDescending(o => o.CreatedAt)
                       .Include(o => o.Items.Select(i => i.Product))
                       .ToList();
        return View(orders);
    }

    [Authorize]
    public ActionResult Details(int id)
    {
        var uid = User.Identity.GetUserId();
        var order = db.Orders
                      .Include(o => o.Items.Select(i => i.Product))
                      .Include(o => o.StatusHistories)
                      .FirstOrDefault(o => o.Id == id && o.UserId == uid);
        if (order == null) return HttpNotFound();
        return View(order);
    }

    // Allow user cancel when status is New (or other logic)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public ActionResult Cancel(int id, string note)
    {
        var uid = User.Identity.GetUserId();
        var order = db.Orders.FirstOrDefault(o => o.Id == id && o.UserId == uid);
        if (order == null) return HttpNotFound();

        if (order.Status == OrderStatus.New)
        {
            order.Status = OrderStatus.Cancelled;
            db.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = OrderStatus.Cancelled,
                CreatedAt = DateTime.UtcNow,
                Note = note ?? "Khách hàng huỷ"
            });
            db.SaveChanges();
        }

        return RedirectToAction("Details", new { id = id });
    }
}
