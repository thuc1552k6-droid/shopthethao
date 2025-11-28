using shopthethao.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;

namespace shopthethao.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(ApplicationDbContext context)
        {
            if (!context.Products.Any())
            {
                // Lấy ID các danh mục (nếu cần)
                var categoryVot = context.Categories.FirstOrDefault(c => c.Name == "Vợt Cầu Lông");
                var categoryGiay = context.Categories.FirstOrDefault(c => c.Name == "Giày Cầu Lông");
                var categoryAo = context.Categories.FirstOrDefault(c => c.Name == "Áo Cầu Lông");

                context.Products.AddOrUpdate(
                    new Product
                    {
                        Name = "Vợt Yonex Astrox 99",
                        Price = 2590000,
                        Stock = 10,
                        ImageUrl = "/Content/images/vot1.jpg",
                        IsActive = true,
                        CategoryId = categoryVot.Id
                    },
                    new Product
                    {
                        Name = "Giày Lining Turbo 200",
                        Price = 1890000,
                        Stock = 15,
                        ImageUrl = "/Content/images/giay1.jpg",
                        IsActive = true,
                        CategoryId = categoryGiay.Id
                    },
                    new Product
                    {
                        Name = "Áo Cầu Lông Victor Nam",
                        Price = 390000,
                        Stock = 30,
                        ImageUrl = "/Content/images/ao1.jpg",
                        IsActive = true,
                        CategoryId = categoryAo.Id
                    }
                );
            }

        }
    }
}