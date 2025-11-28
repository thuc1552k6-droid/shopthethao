using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using shopthethao.Models;

namespace shopthethao.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminProducts
        public ActionResult Index(string q = null)
        {
            var items = db.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                items = items.Where(p => p.Name.Contains(q) || p.Description.Contains(q));
                ViewBag.Search = q;
            }

            var list = items.OrderByDescending(p => p.Id).ToList();
            return View(list);
        }

        // GET: AdminProducts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // GET: AdminProducts/Create
        public ActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories.OrderBy(c => c.Name).ToList(), "Id", "Name");
            return View();
        }

        // POST: AdminProducts/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Product model, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(db.Categories.OrderBy(c => c.Name).ToList(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            // upload ảnh nếu có
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                var uploads = Server.MapPath("~/Content/Uploads/Products");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(uploads, fileName);
                imageFile.SaveAs(path);

                model.ImageUrl = "/Content/Uploads/Products/" + fileName;
            }

            model.IsActive = true;
            db.Products.Add(model);
            db.SaveChanges();
            TempData["toast"] = "Tạo sản phẩm thành công.";
            return RedirectToAction("Index");
        }

        // GET: AdminProducts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            ViewBag.Categories = new SelectList(db.Categories.OrderBy(c => c.Name).ToList(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: AdminProducts/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Product model, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(db.Categories.OrderBy(c => c.Name).ToList(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            var prod = db.Products.Find(model.Id);
            if (prod == null) return HttpNotFound();

            // cập nhật các trường hiện có trong model của bạn
            prod.Name = model.Name;
            prod.Description = model.Description;
            prod.Price = model.Price;
            prod.Stock = model.Stock;
            prod.CategoryId = model.CategoryId;
            prod.IsActive = model.IsActive;
            prod.ColorOptions = model.ColorOptions;
            prod.SizeOptions = model.SizeOptions;
            prod.Specs = model.Specs;

            // xử lý ảnh mới (nếu có) — xóa ảnh cũ là tuỳ chọn; ở đây mình chỉ ghi đè url mới
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                var uploads = Server.MapPath("~/Content/Uploads/Products");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(uploads, fileName);
                imageFile.SaveAs(path);

                prod.ImageUrl = "/Content/Uploads/Products/" + fileName;
            }

            db.Entry(prod).State = EntityState.Modified;
            db.SaveChanges();

            TempData["toast"] = "Cập nhật sản phẩm thành công.";
            return RedirectToAction("Index");
        }

        // GET: AdminProducts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // POST: AdminProducts/DeleteConfirmed/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            // (tuỳ bạn muốn xóa file ảnh cũ) — mình chỉ xóa bản ghi:
            db.Products.Remove(product);
            db.SaveChanges();
            TempData["toast"] = "Xóa sản phẩm thành công.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
