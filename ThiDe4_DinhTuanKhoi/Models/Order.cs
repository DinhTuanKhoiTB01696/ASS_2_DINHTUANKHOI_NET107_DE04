using System;
using System.ComponentModel.DataAnnotations;

namespace ThiDe4_DinhTuanKhoi.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Tên khách hàng bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được quá dài")]
        public string CustomerName { get; set; } = string.Empty;

        // HOÀN TOÀN BỎ [Range] ĐI
        // TotalAmount do backend tính và gán, không cần validation từ form
        public decimal TotalAmount { get; set; }
    }
}