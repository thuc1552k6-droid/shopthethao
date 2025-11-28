using shopthethao.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace shopthethao.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminDashboard
        public ActionResult Index()
        {
            // Tổng số sản phẩm
            var totalProducts = db.Products.Count(p => p.IsActive);

            // Tổng số đơn hàng
            var totalOrders = db.Orders.Count();

            // Tổng số user (hoặc user đã đăng ký)
            var totalUsers = db.Users.Count();

            // Doanh thu hôm nay (giả định có Order.TotalAmount và Order.CreatedAt)
            var today = DateTime.Today;
            var revenueToday = db.Orders
                                 .Where(o => DbFunctions.TruncateTime(o.CreatedAt) == today)
                                 .Select(o => (decimal?)o.TotalAmount)
                                 .Sum() ?? 0m;

            // Top 6 sản phẩm bán chạy (giả định có OrderItems với ProductId và Quantity)
            var topProducts = (from oi in db.OrderItems
                               group oi by oi.ProductId into g
                               join p in db.Products on g.Key equals p.Id
                               orderby g.Sum(x => x.Quantity) descending
                               select new TopProductVM
                               {
                                   ProductId = p.Id,
                                   Name = p.Name,
                                   Sold = g.Sum(x => x.Quantity),
                                   ImageUrl = p.ImageUrl
                               }).Take(6).ToList();

            // Recent orders (6)
            var recentOrders = db.Orders
                                 .OrderByDescending(o => o.CreatedAt)
                                 .Take(6)
                                 .Select(o => new OrderSummaryVM
                                 {
                                     Id = o.Id,
                                     CustomerName = o.CustomerName,
                                     TotalAmount = o.TotalAmount,
                                     Status = o.Status.ToString(),

                                     CreatedAt = o.CreatedAt
                                 }).ToList();

            // Revenue last 7 days for chart
            var last7 = Enumerable.Range(0, 7)
                                  .Select(i => new {
                                      Day = DateTime.Today.AddDays(-6 + i),
                                      DateKey = DateTime.Today.AddDays(-6 + i)
                                  }).ToList();

            var revenueSeries = last7.Select(d =>
                new {
                    Date = d.Day.ToString("dd/MM"),
                    Value = db.Orders
                              .Where(o => DbFunctions.TruncateTime(o.CreatedAt) == d.DateKey)
                              .Select(o => (decimal?)o.TotalAmount).Sum() ?? 0m
                }).ToList();

            var vm = new AdminDashboardVM
            {
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalUsers = totalUsers,
                RevenueToday = revenueToday,
                TopProducts = topProducts,
                RecentOrders = recentOrders,
                RevenueSeries = revenueSeries.Select(x => new KeyValuePair<string, decimal>(x.Date, x.Value)).ToList()
            };

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    // ViewModels (bỏ vào cùng file cho nhanh)
    public class AdminDashboardVM
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalUsers { get; set; }
        public decimal RevenueToday { get; set; }
        public List<TopProductVM> TopProducts { get; set; }
        public List<OrderSummaryVM> RecentOrders { get; set; }
        public List<KeyValuePair<string, decimal>> RevenueSeries { get; set; }
    }

    public class TopProductVM
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Sold { get; set; }
        public string ImageUrl { get; set; }
    }

    public class OrderSummaryVM
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
