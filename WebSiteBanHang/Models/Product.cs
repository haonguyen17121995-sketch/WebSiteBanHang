using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // ĐÃ THÊM THƯ VIỆN NÀY

namespace WebSiteBanHang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Range(0.01, 1000000000)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        // Thêm [ValidateNever] vào đây
        [ValidateNever]
        public List<ProductImage>? Images { get; set; }

        public int CategoryId { get; set; }

        // Thêm [ValidateNever] vào đây để sửa lỗi gãy form
        [ValidateNever]
        public Category? Category { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}