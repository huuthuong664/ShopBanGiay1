using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopbangiay.Data;
using shopbangiay.Models;
using shopbangiay.ViewModels;
using System.Linq;

namespace shopbangiay.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được vào
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ================== Dashboard ==================
        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new AdminDashboardViewModel();

            // Tổng số giày
            viewModel.TotalShoes = await _db.Shoes.CountAsync();

            // Tổng số người dùng
            viewModel.TotalUsers = await _userManager.Users.CountAsync();

            // Tổng sản phẩm đã bán (dựa trên OrderDetails)
            viewModel.TotalItemsSold = await _db.OrderDetails.SumAsync(od => (int?)od.Quantity) ?? 0;

            // --- Biểu đồ cột: Số lượng giày theo thương hiệu ---
            if (await _db.Shoes.AnyAsync())
            {
                var shoesByBrand = await _db.Shoes
                    .GroupBy(s => s.Brand)
                    .Select(g => new { Brand = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToListAsync();

                viewModel.ChartLabels = shoesByBrand.Select(x => x.Brand).ToList();
                viewModel.ChartData = shoesByBrand.Select(x => x.Count).ToList();
                viewModel.ChartTitle = "Số Lượng Giày Theo Thương Hiệu (Top 5)";
            }
            else
            {
                viewModel.ChartLabels = new List<string>();
                viewModel.ChartData = new List<int>();
                viewModel.ChartTitle = "Không có dữ liệu giày để hiển thị.";
            }

            // --- Biểu đồ tròn: Sản phẩm bán chạy ---
            if (await _db.OrderDetails.AnyAsync())
            {
                var bestSelling = await _db.OrderDetails
                    .GroupBy(od => od.ProductName)
                    .Select(g => new { ProductName = g.Key, QuantitySold = g.Sum(od => od.Quantity) })
                    .OrderByDescending(x => x.QuantitySold)
                    .Take(5)
                    .ToListAsync();

                viewModel.ItemsSoldLabels = bestSelling.Select(x => x.ProductName).ToList();
                viewModel.ItemsSoldData = bestSelling.Select(x => x.QuantitySold).ToList();
                viewModel.ItemsSoldChartTitle = "Sản Phẩm Bán Chạy (Top 5)";
            }
            else
            {
                viewModel.ItemsSoldLabels = new List<string>();
                viewModel.ItemsSoldData = new List<int>();
                viewModel.ItemsSoldChartTitle = "Không có dữ liệu sản phẩm đã bán.";
            }

            return View(viewModel);
        }

        // ================== Quản lý sản phẩm ==================
        public async Task<IActionResult> ManageProducts()
        {
            var products = await _db.Shoes.ToListAsync();
            return View(products); // Views/Admin/ManageProducts.cshtml
        }

        // ================== Quản lý người dùng ==================
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users); // Views/Admin/ManageUsers.cshtml
        }

        // ================== Quản lý đơn hàng ==================
        public async Task<IActionResult> ManageOrders()
        {
            var orders = await _db.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Shoe)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders); // Views/Admin/ManageOrders.cshtml
        }

        // Chi tiết đơn hàng cho Admin
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _db.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Shoe)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            return View(order); // Views/Admin/OrderDetails.cshtml
        }

        // ================== ✅ Xác nhận đơn hàng ==================
        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.OrderStatus = "Completed";
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đơn hàng #{order.OrderId} đã được xác nhận!";
            return RedirectToAction("ManageOrders");
        }

        // ================== ✅ Từ chối đơn hàng ==================
        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.OrderStatus = "Cancelled";
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();

            TempData["ErrorMessage"] = $"Đơn hàng #{order.OrderId} đã bị từ chối!";
            return RedirectToAction("ManageOrders");
        }
    }
}
