using System.Linq;
using System.Web.Mvc;
using shopthethao.Models;

namespace shopthethao.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View();
        }

        // Lấy danh mục để dùng trong layout
        [ChildActionOnly]
        public PartialViewResult CategoryMenu()
        {
            var categories = db.Categories.OrderBy(c => c.Name).ToList();
            return PartialView("_CategoryMenu", categories);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
