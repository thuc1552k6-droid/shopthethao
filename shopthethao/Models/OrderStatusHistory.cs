using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace shopthethao.Models
{
    public class OrderStatusHistory
    {
        [Key]
        public int Id { get; set; }

        // Khóa ngoại tới Order
        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        // --- giữ property cũ (nếu DB hiện tại đã có cột này)
        // (views / checkout / orders controller cũ có thể đang đọc Status/CreatedAt)
        public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string Note { get; set; }

        // ------------------------
        // Các trường mới (AdminOrdersController dùng)
        // ------------------------
        // Trạng thái trước / sau (controller mình đưa yêu cầu có From/To)
        public OrderStatus FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }

        // Ai thay đổi (userId nếu bạn dùng Identity)
        public string ChangedByUserId { get; set; }

        // Thời điểm thay đổi (riêng với CreatedAt)
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
