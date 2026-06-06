using Microsoft.AspNetCore.Identity;

namespace WebSiteBanHang.Models
{
    // Bắt buộc phải kế thừa từ IdentityUser
    public class ApplicationUser : IdentityUser
    {
        public string? Address { get; set; }

        public string? Age { get; set; }

        public string FullName { get; set; } = "";
    }
}