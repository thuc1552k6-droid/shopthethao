using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace shopthethao.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(150)] public string Name { get; set; }
        [StringLength(2000)] public string Description { get; set; }
        [Column(TypeName = "money")] public decimal Price { get; set; }
        public int Stock { get; set; }
        [StringLength(255)] public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public bool IsActive { get; set; } = true; [StringLength(500)]
        public string ColorOptions { get; set; }   // ví dụ: "Dark Olive,Black/Red,Blue"

        [StringLength(500)]
        public string SizeOptions { get; set; }    // ví dụ: "4U5,4U6"

        public string Specs { get; set; }          // mỗi dòng "Tên: Giá trị"

    }
}