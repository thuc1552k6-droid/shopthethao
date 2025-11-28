using System;
using System.Diagnostics;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using shopthethao.Models;

namespace shopthethao
{
    public static class RoleInitializer
    {
        public static void SeedRolesAndAdmin()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
                    var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

                    Debug.WriteLine("RoleInitializer: start seeding roles");

                    if (!roleManager.RoleExists("Admin"))
                    {
                        var r = roleManager.Create(new IdentityRole("Admin"));
                        Debug.WriteLine("Create Admin role: " + (r.Succeeded ? "OK" : string.Join(", ", r.Errors)));
                    }
                    else Debug.WriteLine("Admin role already exists");

                    if (!roleManager.RoleExists("User"))
                    {
                        var r2 = roleManager.Create(new IdentityRole("User"));
                        Debug.WriteLine("Create User role: " + (r2.Succeeded ? "OK" : string.Join(", ", r2.Errors)));
                    }
                    else Debug.WriteLine("User role already exists");

                    string adminEmail = "admin@shop.com";
                    var adminUser = userManager.FindByEmail(adminEmail);
                    if (adminUser == null)
                    {
                        var admin = new ApplicationUser
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            FullName = "Admin",
                            Address = "Admin address"
                        };

                        // Nếu password policy gây lỗi, đổi chuỗi thành 1 password mạnh hơn
                        var createResult = userManager.Create(admin, "Admin@12345!");
                        Debug.WriteLine("Create admin user: " + (createResult.Succeeded ? "OK" : string.Join(" | ", createResult.Errors)));

                        if (createResult.Succeeded)
                        {
                            var addRoleResult = userManager.AddToRole(admin.Id, "Admin");
                            Debug.WriteLine("AddToRole admin: " + (addRoleResult.Succeeded ? "OK" : string.Join(" | ", addRoleResult.Errors)));
                        }
                    }
                    else
                    {
                        Debug.WriteLine("Admin user already exists: " + adminUser.Email);
                        var roles = userManager.GetRoles(adminUser.Id);
                        Debug.WriteLine("Admin roles: " + string.Join(",", roles));

                        if (!roles.Contains("Admin"))
                        {
                            var add = userManager.AddToRole(adminUser.Id, "Admin");
                            Debug.WriteLine("AddToRole existing admin: " + (add.Succeeded ? "OK" : string.Join(" | ", add.Errors)));
                        }
                    }

                    Debug.WriteLine("RoleInitializer: finished");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RoleInitializer EX: " + ex.Message + " / " + ex.InnerException?.Message);
                throw;
            }
        }
    }
}
