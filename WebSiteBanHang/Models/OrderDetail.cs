using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebSiteBanHang.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }

        // Liên kết tới đơn hàng chung ở trên
        [Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        [ValidateNever]
        public Order Order { get; set; }

        // Liên kết tới sản phẩm hải sản được mua
        [Required]
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        [ValidateNever]
        public Product Product { get; set; }

        public int Count { get; set; } // Số lượng mua
        public decimal Price { get; set; } // Giá tại thời điểm mua
    }
}