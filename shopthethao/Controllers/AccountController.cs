using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using shopthethao.Models;
using Microsoft.AspNet.Identity.EntityFramework;

namespace shopthethao.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public AccountController() { }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        // --- OWIN managers ---
        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set { _signInManager = value; }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set { _userManager = value; }
        }

        private IAuthenticationManager AuthenticationManager => HttpContext.GetOwinContext().Authentication;

        // ============================
        // LOGIN
        // ============================
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            model.Email = (model.Email ?? "").Trim();

            var user = await UserManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Tài khoản không tồn tại.");
                return View(model);
            }

            var result = await SignInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, shouldLockout: false);

            switch (result)
            {
                case SignInStatus.Success:
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return Redirect(returnUrl);
                    return RedirectToAction("Index", "Products");
                case SignInStatus.LockedOut:
                    ModelState.AddModelError("", "Tài khoản bị khóa.");
                    break;
                default:
                    ModelState.AddModelError("", "Sai email hoặc mật khẩu.");
                    break;
            }

            return View(model);
        }

        // ============================
        // REGISTER
        // ============================
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            model.Email = (model.Email ?? "").Trim();
            model.FullName = model.FullName?.Trim();
            model.Address = model.Address?.Trim();

            if (!ModelState.IsValid) return View(model);

            var existed = await UserManager.FindByEmailAsync(model.Email);
            if (existed != null)
            {
                ModelState.AddModelError("", "Email đã được đăng ký trước đó.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Address = model.Address
            };

            var result = await UserManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            // Assign "User" role (ensure role exists via RoleInitializer)
            await UserManager.AddToRoleAsync(user.Id, "User");

            await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
            TempData["toast"] = "Đăng ký thành công. Bạn đã được đăng nhập!";
            return RedirectToAction("Index", "Products");
        }

        // ============================
        // LOGOFF
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Products");
        }

        // ============================
        // PROFILE / MANAGE (basic)
        // ============================
        [Authorize]
        public ActionResult Manage()
        {
            var userId = User.Identity.GetUserId();
            var user = UserManager.FindById(userId);
            var vm = new ManageViewModel
            {
                Email = user?.Email,
                FullName = user?.FullName,
                Address = user?.Address
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Manage(ManageViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var userId = User.Identity.GetUserId();
            var user = UserManager.FindById(userId);
            if (user == null) return RedirectToAction("Login");

            user.FullName = model.FullName?.Trim();
            user.Address = model.Address?.Trim();

            var res = UserManager.Update(user);
            if (!res.Succeeded)
            {
                AddErrors(res);
                return View(model);
            }

            TempData["toast"] = "Cập nhật thông tin thành công.";
            return RedirectToAction("Manage");
        }

        // Change password
        [Authorize]
        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.OldPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
            if (user != null)
            {
                await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
            }
            TempData["toast"] = "Đổi mật khẩu thành công.";
            return RedirectToAction("Manage");
        }

        // ============================
        // FORGOT / RESET (skeleton)
        // ============================
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await UserManager.FindByEmailAsync(model.Email);
            if (user == null) return RedirectToAction("ForgotPasswordConfirmation");

            var token = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
            // TODO: send token via email
            TempData["toast"] = "Yêu cầu đặt lại mật khẩu đã được gửi (chưa bật email trong dev).";
            return RedirectToAction("ForgotPasswordConfirmation");
        }

        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult ResetPassword(string userId, string code)
        {
            if (code == null) return View("Error");
            var vm = new ResetPasswordViewModel { UserId = userId, Code = code };
            return View(vm);
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await UserManager.ResetPasswordAsync(model.UserId, model.Code, model.NewPassword);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }
            return RedirectToAction("ResetPasswordConfirmation");
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        // Utilities / Debug helpers (CreateTestUser, ForceSeedAdmin)
        [AllowAnonymous]
        public async Task<ActionResult> CreateTestUser()
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = "test@local.test",
                    Email = "test@local.test",
                    FullName = "Test",
                    Address = "Local"
                };

                var result = await UserManager.CreateAsync(user, "Test@12345");
                if (result.Succeeded) return Content("OK - created");
                return Content("Failed: " + string.Join(" | ", result.Errors));
            }
            catch (Exception ex)
            {
                return Content("Exception: " + ex.Message + " / " + ex.InnerException?.Message);
            }
        }

        [AllowAnonymous]
        public ActionResult ForceSeedAdmin()
        {
            try
            {
                using (var db = new ApplicationDbContext())
                {
                    var userStore = new UserStore<ApplicationUser>(db);
                    var userManager = new UserManager<ApplicationUser>(userStore);
                    var roleStore = new RoleStore<IdentityRole>(db);
                    var roleManager = new RoleManager<IdentityRole>(roleStore);

                    if (!roleManager.RoleExists("Admin"))
                        roleManager.Create(new IdentityRole("Admin"));
                    if (!roleManager.RoleExists("User"))
                        roleManager.Create(new IdentityRole("User"));

                    string adminEmail = "admin@shop.com";
                    var admin = userManager.FindByEmail(adminEmail);
                    if (admin == null)
                    {
                        admin = new ApplicationUser
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            FullName = "Admin",
                            Address = "Admin address"
                        };

                        var create = userManager.Create(admin, "Admin@12345!");
                        if (!create.Succeeded)
                            return Content("Create admin Failed: " + string.Join(" | ", create.Errors));
                    }

                    var roles = userManager.GetRoles(admin.Id);
                    if (!roles.Contains("Admin"))
                    {
                        var addRole = userManager.AddToRole(admin.Id, "Admin");
                        if (!addRole.Succeeded)
                            return Content("AddToRole Failed: " + string.Join(" | ", addRole.Errors));
                    }

                    return Content("OK - Admin ensured. Email: " + adminEmail + " Roles: " + string.Join(",", userManager.GetRoles(admin.Id)));
                }
            }
            catch (Exception ex)
            {
                return Content("Exception: " + ex.Message + (ex.InnerException != null ? " / " + ex.InnerException.Message : ""));
            }
        }
        // DEBUG ONLY: force set admin password without token provider (REMOVE AFTER USE)
        [AllowAnonymous]
        public ActionResult ForceResetAdminPwdNoToken(string pwd = "Admin@12345!")
        {
            try
            {
                using (var db = new ApplicationDbContext())
                {
                    var userStore = new UserStore<ApplicationUser>(db);
                    var userManager = new UserManager<ApplicationUser>(userStore);

                    string adminEmail = "admin@shop.com";
                    var admin = userManager.FindByEmail(adminEmail);
                    if (admin == null) return Content("Admin not found.");

                    // Hash the new password and assign it directly (bypass token)
                    admin.PasswordHash = userManager.PasswordHasher.HashPassword(pwd);

                    var updateRes = userManager.Update(admin);
                    if (!updateRes.Succeeded)
                        return Content("Update failed: " + string.Join(" | ", updateRes.Errors));

                    return Content("OK - password set. Email: " + adminEmail + " NewPwd: " + pwd);
                }
            }
            catch (Exception ex)
            {
                return Content("Exception: " + ex.Message + (ex.InnerException != null ? " / " + ex.InnerException.Message : ""));
            }
        }


        // Helpers
        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Products");
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error);
        }

        [AllowAnonymous]
        public ActionResult Index()
        {
            return RedirectToAction("Login");
        }

    }
}
