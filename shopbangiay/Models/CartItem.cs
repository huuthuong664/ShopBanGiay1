using System.ComponentModel.DataAnnotations; // Cần thiết cho thuộc tính [Key]

namespace shopbangiay.Models // THAY THẾ bằng namespace thực tế của dự án bạn
{
    public class CartItem
    {
        [Key] // Dòng này đánh dấu CartItemId là khóa chính
        public int CartItemId { get; set; } // Thuộc tính khóa chính

        public int ProductId { get; set; } // ID của sản phẩm (giày)

        public string ProductName { get; set; } = string.Empty; // TÊN của sản phẩm

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public CartItem(int productId, string productName, decimal price, int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }

        public CartItem()
        {
            ProductName = string.Empty;
        }

        public decimal TotalPrice => Price * Quantity;
    }
}
