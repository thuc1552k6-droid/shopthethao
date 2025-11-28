using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace shopthethao.Models
{
    public class CheckoutVM
    {
        [Required, StringLength(150)]
        [Display(Name = "Họ tên")]
        public string CustomerName { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required, StringLength(300)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; }

        // Alias cho view cũ nếu gọi Address
        public string Address
        {
            get => ShippingAddress;
            set => ShippingAddress = value;
        }

        [EmailAddress]
        public string Email { get; set; }   // <-- thêm email

        public string PaymentMethod { get; set; } = "COD";

        public string ShippingMethod { get; set; } = "Standard"; // <-- thêm shipping method

        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal ShippingFee { get; set; } = 30000m;
        public string CouponCode { get; set; }
        public string VoucherCode { get; set; }

        [Display(Name = "Tạm tính")]
        public decimal SubTotal { get; set; } = 0m;

        [Display(Name = "Giảm giá")]
        public decimal Discount { get; set; } = 0m;

        [Display(Name = "Tổng thanh toán")]
        public decimal Total
        {
            get
            {
                var t = SubTotal + ShippingFee - Discount;
                return t < 0 ? 0 : t;
            }
        }
    }
}
