using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace shopthethao.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; }

        [StringLength(120)]
        public string Slug { get; set; } // "ao", "giay", "vot" (tùy bạn đặt)

        // Mô tả mẫu hiển thị cho tất cả sản phẩm thuộc loại này
        public string DescriptionTemplateHtml { get; set; } // NVARCHAR(MAX)

        public virtual ICollection<Product> Products { get; set; }
    }
}