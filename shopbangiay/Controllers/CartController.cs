using Microsoft.AspNetCore.Mvc;
using shopbangiay.Models; // Cần thiết để truy cập Models như CartItem, Shoe
using shopbangiay.Extensions; // RẤT QUAN TRỌNG: Thêm dòng này để sử dụng SetObject/GetObject
using System.Collections.Generic; // Cần thiết để làm việc với List
using System.Linq; // Cần thiết để sử dụng LINQ (FirstOrDefault, Where, etc.)
using Microsoft.EntityFrameworkCore; // Cần thiết để sử dụng các phương thức LINQ của EF Core với _db
using shopbangiay.Data; // Cần thiết để truy cập ApplicationDbContext

namespace shopbangiay.Controllers // Đảm bảo namespace này khớp với tên_project.Controllers của bạn
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db; // Đã khai báo và tiêm đúng cách

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Action hiển thị nội dung giỏ hàng
        public async Task<IActionResult> Index()
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Enrich cart items with current product details (Name, Price) from _db.Shoes
            foreach (var item in cart)
            {
                var shoe = await _db.Shoes.FirstOrDefaultAsync(s => s.ShoeId == item.ProductId); // Sử dụng _db
                if (shoe != null)
                {
                    item.ProductName = shoe.Name; // Cập nhật ProductName từ Shoe
                    item.Price = shoe.Price;     // Cập nhật Price từ Shoe
                    // Nếu bạn muốn ImageUrl cho hiển thị, bạn cần thêm nó vào CartItem trước
                    // và sau đó gán ở đây: item.ImageUrl = shoe.ImageUrl;
                }
            }

            return View(cart);
        }

        // Action để xóa một mặt hàng khỏi giỏ hàng
        [HttpPost]
        public IActionResult RemoveFromCart(int productId) // SỬ DỤNG ProductId
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Tìm mặt hàng trong giỏ để xóa
            var itemToRemove = cart.FirstOrDefault(item => item.ProductId == productId); // SỬ DỤNG ProductId

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                HttpContext.Session.SetObject("Cart", cart);
                TempData["SuccessMessage"] = "Sản phẩm đã được xóa khỏi giỏ hàng.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
            }

            return RedirectToAction("Index");
        }

        // Action để cập nhật số lượng sản phẩm trong giỏ hàng
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity) // SỬ DỤNG ProductId
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            var itemToUpdate = cart.FirstOrDefault(item => item.ProductId == productId); // SỬ DỤNG ProductId

            if (itemToUpdate != null)
            {
                if (quantity > 0)
                {
                    itemToUpdate.Quantity = quantity;
                    TempData["SuccessMessage"] = "Số lượng đã được cập nhật.";
                }
                else
                {
                    // Nếu số lượng là 0 hoặc âm, xóa sản phẩm khỏi giỏ
                    cart.Remove(itemToUpdate);
                    TempData["SuccessMessage"] = "Sản phẩm đã được xóa khỏi giỏ hàng.";
                }
                HttpContext.Session.SetObject("Cart", cart);
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
            }

            return RedirectToAction("Index");
        }
    }
}
