using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace shopbangiay.Models // Đảm bảo namespace này khớp với project của bạn
{
    public class Shoe
    {
        public int ShoeId { get; set; }

        [Required, Display(Name = "Tên giày")]
        public string Name { get; set; } = null!;

        [Display(Name = "Thương hiệu")]
        public string Brand { get; set; } = null!;

        [Display(Name = "Giá (VND)")]
        public decimal Price { get; set; }

        [Display(Name = "Size")]
        public string Size { get; set; } = null!;

        [Display(Name = "Số lượng")]
        public int Stock { get; set; }

        [Display(Name = "Ảnh")]
        public string? ImageUrl { get; set; } // Cho phép null
    }
}
