using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace shopthethao.Models
{
    public class Order
    {
        public Order()
        {
            Items = new List<OrderItem>();
            StatusHistories = new List<OrderStatusHistory>();
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.New;
        }

        public int Id { get; set; }

        public string UserId { get; set; } // optional

        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "money")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "money")]
        public decimal ShippingFee { get; set; }

        [Column(TypeName = "money")]
        public decimal Discount { get; set; }

        [Column(TypeName = "money")]
        public decimal Total { get; set; }

        // 👉 STATUS DÙNG ENUM (ĐÃ SỬA)
        public OrderStatus Status { get; set; }

        [Required, StringLength(150)]
        public string CustomerName { get; set; }

        [Required, StringLength(20)]
        public string Phone { get; set; }

        [Required, StringLength(300)]
        public string ShippingAddress { get; set; }

        // Alias (không map DB) để tương thích với controller cũ / các view khác
        [NotMapped]
        public string Address
        {
            get => ShippingAddress;
            set => ShippingAddress = value;
        }

        [StringLength(30)]
        public string PaymentMethod { get; set; } = "COD";

        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(50)]
        public string VoucherCode { get; set; }

        [StringLength(30)]
        public string ShippingMethod { get; set; } = "Standard";

        // Navigation
        public virtual ICollection<OrderItem> Items { get; set; }
        public virtual ICollection<OrderStatusHistory> StatusHistories { get; set; }

        // ----------------------------
        // ALIASES (ĐỂ ADMIN CONTROLLER HOẠT ĐƯỢC NGAY)
        // Không tạo cột DB mới vì có [NotMapped]
        // ----------------------------

        [NotMapped]
        public string RecipientName
        {
            get => CustomerName;
            set => CustomerName = value;
        }

        [NotMapped]
        public string RecipientPhone
        {
            get => Phone;
            set => Phone = value;
        }

        [NotMapped]
        public string RecipientAddress
        {
            get => ShippingAddress;
            set => ShippingAddress = value;
        }

        [NotMapped]
        public decimal TotalAmount
        {
            get => Total;
            set => Total = value;
        }

        // Controller cũ mong đợi property tên "StatusHistory"
        [NotMapped]
        public virtual ICollection<OrderStatusHistory> StatusHistory
        {
            get => StatusHistories;
            set
            {
                // giữ logic nếu cần gán từ controller
                StatusHistories = value ?? new List<OrderStatusHistory>();
            }
        }
    }

    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column(TypeName = "money")]
        public decimal UnitPrice { get; set; }

        [NotMapped]
        public decimal LineTotal => UnitPrice * Quantity;

        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }

        public string Color { get; set; }
        public string Size { get; set; }

        // Alias để backward compatibility
        [NotMapped]
        public string ProductName
        {
            get => Product?.Name ?? _productName;
            set => _productName = value;
        }
        private string _productName;

        [NotMapped]
        public decimal Price
        {
            get => UnitPrice;
            set => UnitPrice = value;
        }
    }
}
