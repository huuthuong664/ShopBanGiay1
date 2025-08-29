using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần thiết để sử dụng các phương thức như FirstOrDefaultAsync, ToListAsync
using shopbangiay.Data; // Cần thiết để truy cập ApplicationDbContext
using shopbangiay.Models; // Cần thiết để truy cập các Models như Shoe, CartItem
using shopbangiay.Extensions; // RẤT QUAN TRỌNG: Thêm dòng này để sử dụng SetObject/GetObject
using System.Collections.Generic; // Cần thiết để làm việc với List
using System.Linq; // Cần thiết để sử dụng LINQ (FirstOrDefault, Where, etc.)
using Microsoft.AspNetCore.Authorization; // RẤT QUAN TRỌNG: Thêm dòng này để sử dụng [Authorize]

namespace shopbangiay.Controllers // Đảm bảo namespace này khớp với tên_project.Controllers của bạn
{
    public class ShoesController : Controller
    {
        private readonly ApplicationDbContext _db; // Đã khai báo và tiêm đúng cách

        public ShoesController(ApplicationDbContext db)
        {
            _db = db; // Gán _db đã tiêm vào biến _db cục bộ
        }

        // Action hiển thị danh sách sản phẩm (giày) - KHÔNG CẦN QUYỀN ADMIN
        public async Task<IActionResult> Index()
        {
            var shoes = await _db.Shoes.ToListAsync(); // Sử dụng _db để lấy danh sách giày
            return View(shoes);
        }

        // Action để thêm sản phẩm (giày) vào giỏ hàng - KHÔNG CẦN QUYỀN ADMIN
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var shoe = await _db.Shoes.FirstOrDefaultAsync(s => s.ShoeId == productId);

            if (shoe == null)
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index");
            }

            // Lấy giỏ hàng từ Session
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Kiểm tra xem sản phẩm đã có trong giỏ chưa, SỬ DỤNG ProductId trên CartItem
            var existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var newItem = new CartItem(
                    productId: shoe.ShoeId, // Dùng ShoeId của Shoe làm ProductId cho CartItem
                    productName: shoe.Name, // Dùng Name của Shoe làm ProductName cho CartItem
                    price: shoe.Price,
                    quantity: quantity
                );
                cart.Add(newItem);
            }

            // Lưu giỏ hàng đã cập nhật vào Session
            HttpContext.Session.SetObject("Cart", cart);

            TempData["SuccessMessage"] = $"{shoe.Name} đã được thêm vào giỏ hàng!";
            return RedirectToAction("Index", "Cart"); // Chuyển hướng đến trang giỏ hàng
        }

        // Action để thêm sản phẩm mới (dành cho Admin) - ĐƯỢC BẢO VỆ BỞI QUYỀN ADMIN
        [Authorize(Roles = "Admin")] // Dòng này bảo vệ hành động này
        [HttpGet]
        public IActionResult Create()
        {
            return View(); // View để thêm sản phẩm mới
        }

        // Action POST để xử lý việc thêm sản phẩm mới
        [Authorize(Roles = "Admin")] // Bảo vệ hành động POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Shoe shoe)
        {
            if (ModelState.IsValid)
            {
                _db.Add(shoe);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Sản phẩm đã được thêm thành công.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi thêm sản phẩm.";
            return View(shoe);
        }

        // Action hiển thị chi tiết sản phẩm (cho mọi người dùng)
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shoe = await _db.Shoes
                .FirstOrDefaultAsync(m => m.ShoeId == id);
            if (shoe == null)
            {
                return NotFound();
            }

            return View(shoe);
        }

        // Action hiển thị form sửa sản phẩm (chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shoe = await _db.Shoes.FindAsync(id);
            if (shoe == null)
            {
                return NotFound();
            }
            return View(shoe);
        }

        // Action POST để xử lý việc sửa sản phẩm (chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ShoeId,Name,Brand,Price,Size,Stock,ImageUrl")] Shoe shoe)
        {
            if (id != shoe.ShoeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(shoe);
                    await _db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Sản phẩm đã được cập nhật thành công.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShoeExists(shoe.ShoeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật sản phẩm.";
            return View(shoe);
        }

        // Helper method để kiểm tra sự tồn tại của Shoe
        private bool ShoeExists(int id)
        {
            return _db.Shoes.Any(e => e.ShoeId == id);
        }

        // Action để xóa sản phẩm (chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shoe = await _db.Shoes
                .FirstOrDefaultAsync(m => m.ShoeId == id);
            if (shoe == null)
            {
                return NotFound();
            }

            return View(shoe);
        }

        // Action POST để xác nhận xóa sản phẩm (chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shoe = await _db.Shoes.FindAsync(id);
            if (shoe != null)
            {
                _db.Shoes.Remove(shoe);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Sản phẩm đã được xóa thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy sản phẩm để xóa.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
