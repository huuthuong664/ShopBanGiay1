using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // Cần thiết cho List
using shopbangiay.Models; // Cần thiết cho CartItem

namespace shopbangiay.ViewModels // Đảm bảo namespace này khớp với project của bạn
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [Display(Name = "Họ và Tên")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; } // Ghi chú từ khách hàng (có thể null)

        public decimal CartTotal { get; set; } // Tổng tiền giỏ hàng (chỉ để hiển thị)
        public List<CartItem> CartItems { get; set; } = new List<CartItem>(); // Danh sách sản phẩm trong giỏ hàng
    }
}
