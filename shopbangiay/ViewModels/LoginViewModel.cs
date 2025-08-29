using System.ComponentModel.DataAnnotations;

namespace shopbangiay.ViewModels // Đảm bảo namespace này khớp với project của bạn
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email, Tên người dùng,\nhoặc Số điện thoại.")]
        [Display(Name = "Email/Tên người dùng/SĐT")]
        public string PhoneNumberOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;
    }
}
