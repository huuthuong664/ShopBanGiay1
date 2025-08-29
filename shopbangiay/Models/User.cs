using System.ComponentModel.DataAnnotations; // Để sử dụng các thuộc tính validation
using System.ComponentModel.DataAnnotations.Schema; // Để cấu hình database

namespace shopbangiay.Models
{
    public class User
    {
        [Key] // Đặt Id làm khóa chính
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [Display(Name = "Họ và tên")]
        [StringLength(100)] // Giới hạn độ dài chuỗi
        public required string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên người dùng.")]
        [Display(Name = "Tên người dùng")]
        [StringLength(50)]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ.")]
        [StringLength(100)]
        public required string Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Display(Name = "Số điện thoại")]
        [StringLength(20)]
        public string? PhoneNumber { get; set; } // Dấu '?' cho phép null nếu không bắt buộc

        [Display(Name = "Địa chỉ")]
        [StringLength(255)]
        public string? Address { get; set; } // Dấu '?' cho phép null nếu không bắt buộc

        [Required]
        // Thuộc tính này sẽ lưu mật khẩu đã được mã hóa (hash)
        public required string PasswordHash { get; set; }

        // Bạn có thể thêm các thuộc tính khác như ngày tạo, vai trò, v.v.
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
