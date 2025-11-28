using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace shopthethao.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }

        // Giữ Name cũ để tương thích, nhưng thêm ProductName cho nhất quán với controller/order
        public string Name { get; set; }

        // Alias cho Name để controller/view có thể dùng ProductName an toàn
        public string ProductName
        {
            get => Name;
            set => Name = value;
        }

        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Tổng tiền mục (computed)
        public decimal Total => Price * Quantity;

        public string Color { get; set; }
        public string Size { get; set; }
    }
}
