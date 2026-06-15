using System.ComponentModel.DataAnnotations;

namespace WebSiteBanHang.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        public string? Note { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Chờ xác nhận";

        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}