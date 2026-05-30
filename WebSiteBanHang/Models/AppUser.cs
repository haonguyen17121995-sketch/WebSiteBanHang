using System.ComponentModel.DataAnnotations;

namespace WebSiteBanHang.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string Password { get; set; }

        public string Role { get; set; } = "Customer"; // Mặc định ai đăng ký cũng là Khách hàng
    }
}