using Microsoft.AspNetCore.Mvc;
using shopbangiay.Models;
using shopbangiay.Extensions;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using shopbangiay.Data;
using shopbangiay.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace shopbangiay.Controllers
{
    [Authorize] // ✅ bắt buộc đăng nhập
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: form thanh toán
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm.";
                return RedirectToAction("Index", "Cart");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cart,
                CartTotal = cart.Sum(item => item.TotalPrice)
            };

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                viewModel.CustomerName = user.UserName ?? string.Empty;
                viewModel.PhoneNumber = user.PhoneNumber ?? string.Empty;
            }

            return View(viewModel);
        }

        // POST: xử lý thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            model.CartItems = cart;
            model.CartTotal = cart.Sum(item => item.TotalPrice);

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    UserId = _userManager.GetUserId(User)!,
                    CustomerName = model.CustomerName,
                    PhoneNumber = model.PhoneNumber,
                    ShippingAddress = model.ShippingAddress,
                    Notes = model.Notes,
                    OrderDate = DateTime.Now,
                    OrderTotal = model.CartTotal,
                    OrderStatus = "Pending"
                };

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                // tạo chi tiết đơn hàng
                foreach (var item in cart)
                {
                    var shoe = await _db.Shoes.FindAsync(item.ProductId);
                    if (shoe != null)
                    {
                        var orderDetail = new OrderDetail
                        {
                            OrderId = order.OrderId,
                            ShoeId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.Price // chỉ gán UnitPrice
                        };
                        _db.OrderDetails.Add(orderDetail);

                        // cập nhật kho
                        shoe.Stock -= item.Quantity;
                        _db.Shoes.Update(shoe);
                    }
                }

                await _db.SaveChangesAsync();

                HttpContext.Session.Remove("Cart");

                TempData["SuccessMessage"] = "Đơn hàng đã được đặt thành công!";
                return RedirectToAction("Confirm", new { orderId = order.OrderId });
            }

            return View("Index", model);
        }

        // GET: xác nhận đơn hàng
        [HttpGet]
        public async Task<IActionResult> Confirm(int orderId)
        {
            var order = await _db.Orders
                                 .Include(o => o.OrderDetails)
                                 .ThenInclude(od => od.Shoe)
                                 .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Index", "Home");
            }

            return View(order);
        }
    }
}
