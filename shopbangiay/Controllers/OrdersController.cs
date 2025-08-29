using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopbangiay.Data;
using shopbangiay.Models;

namespace shopbangiay.Controllers
{
    [Authorize] // ✅ bắt buộc đăng nhập
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ Danh sách đơn hàng của khách hàng hiện tại
        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Shoe)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders); // Views/Orders/MyOrders.cshtml
        }

        // ✅ Xem chi tiết đơn hàng
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Shoe)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return NotFound();

            return View(order); // Views/Orders/Details.cshtml
        }

        // ✅ GET: Sửa đơn hàng (chỉ cho phép khi Pending)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return NotFound();
            if (order.OrderStatus != "Pending")
            {
                TempData["ErrorMessage"] = "Chỉ có thể sửa đơn hàng khi trạng thái là Pending.";
                return RedirectToAction(nameof(MyOrders));
            }

            return View(order); // Views/Orders/Edit.cshtml
        }

        // ✅ POST: Sửa đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            var userId = _userManager.GetUserId(User);

            if (id != order.OrderId) return NotFound();
            if (order.UserId != userId) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Orders.Any(e => e.OrderId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(MyOrders));
            }
            return View(order);
        }

        // ✅ POST: Hủy đơn hàng (chỉ đổi trạng thái)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return NotFound();

            order.OrderStatus = "Cancelled";
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đơn hàng #{order.OrderId} đã được hủy.";
            return RedirectToAction(nameof(MyOrders));
        }

        // ✅ POST: Xóa hẳn đơn hàng (chỉ khi đã hủy)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return NotFound();

            if (order.OrderStatus == "Cancelled")
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Đơn hàng #{order.OrderId} đã bị xóa vĩnh viễn.";
            }
            else
            {
                TempData["ErrorMessage"] = "Chỉ có thể xóa đơn hàng khi đã hủy.";
            }

            return RedirectToAction(nameof(MyOrders));
        }
    }
}
