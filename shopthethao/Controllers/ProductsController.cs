using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using shopthethao.Models;

namespace shopthethao.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: /Products
        public ActionResult Index(string q, string cat, int page = 1)
        {
            var query = db.Products.Include(p => p.Category).AsQueryable();

            // chỉ lấy sản phẩm đang active
            query = query.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(p => p.Name.Contains(q));
                ViewBag.Query = q;
            }

            if (!string.IsNullOrWhiteSpace(cat))
            {
                query = query.Where(p => p.Category != null && p.Category.Slug == cat);
                ViewBag.CategorySlug = cat;
            }

            const int pageSize = 12;
            var total = query.Count();
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);

            // normalize page
            page = Math.Max(1, page);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = query.OrderByDescending(p => p.Id)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View(items);
        }

        // GET: /Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var p = db.Products.Include(x => x.Category).FirstOrDefault(x => x.Id == id.Value && x.IsActive);
            if (p == null) return HttpNotFound();

            return View(p);
        }

        // GET: /Products/Search?q=...
        [HttpGet]
        public ActionResult Search(string q, int? categoryId, int page = 1)
        {
            q = (q ?? "").Trim();
            if (q.Length > 200) q = q.Substring(0, 200);

            var query = db.Products.Include(p => p.Category).AsQueryable();
            query = query.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(p => p.Name.Contains(q));

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            const int pageSize = 12;
            var total = query.Count();
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);

            page = Math.Max(1, page);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var items = query.OrderByDescending(p => p.Id)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            ViewBag.Query = q;
            ViewBag.CategoryId = categoryId;
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View("Search", items);
        }

        // GET: /Products/SearchSuggestions?q=...&categoryId=...
        [HttpGet]
        public JsonResult SearchSuggestions(string q, int? categoryId)
        {
            q = (q ?? "").Trim();
            if (q.Length < 2) return Json(new object[] { }, JsonRequestBehavior.AllowGet);
            if (q.Length > 200) q = q.Substring(0, 200);

            var query = db.Products.Include(p => p.Category).AsQueryable();
            query = query.Where(p => p.IsActive);
            query = query.Where(p => p.Name.Contains(q));

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            var result = query.OrderBy(p => p.Name)
                              .Take(8)
                              .Select(p => new
                              {
                                  p.Id,
                                  p.Name,
                                  CategoryName = p.Category != null ? p.Category.Name : "",
                                  ImageUrl = p.ImageUrl
                              }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
