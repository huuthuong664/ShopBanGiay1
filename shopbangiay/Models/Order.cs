using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace shopbangiay.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // Thông tin người đặt hàng
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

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
        public string? Notes { get; set; }

        // Thông tin đơn hàng
        [Display(Name = "Ngày đặt hàng")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }

        // Alias: Total (không map DB)
        [NotMapped]
        public decimal Total => OrderTotal;

        [Display(Name = "Trạng thái đơn hàng")]
        public string OrderStatus { get; set; } = "Pending";

        // Alias: Status (không map DB)
        [NotMapped]
        public string Status
        {
            get => OrderStatus;
            set => OrderStatus = value;
        }

        // Quan hệ với OrderDetail (luôn có list rỗng, không null)
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // Alias: Details (không map DB)
        [NotMapped]
        public ICollection<OrderDetail> Details
        {
            get => OrderDetails;
            set => OrderDetails = value;
        }
    }
}
