using Microsoft.AspNetCore.Mvc;
using shopbangiay.ViewModels; // Đảm bảo ViewModel của bạn tồn tại và có các trường cần thiết
using shopbangiay.Data; // Để truy cập ApplicationDbContext
using Microsoft.AspNetCore.Identity; // Cần thiết cho UserManager, SignInManager, IdentityUser
using System.Linq; // Cần thiết cho các thao tác LINQ
using Microsoft.EntityFrameworkCore; // Cần thiết cho các phương thức mở rộng của EF Core

namespace shopbangiay.Controllers // THAY THẾ bằng namespace thực tế của Controllers của bạn
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        // private readonly ApplicationDbContext _db; // Đã loại bỏ: Không cần thiết trong Controller này nếu không dùng trực tiếp

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager
            /* , ApplicationDbContext db */) // Đã loại bỏ: Không cần thiết trong Controller này nếu không dùng trực tiếp
        {
            _userManager = userManager;
            _signInManager = signInManager;
            // _db = db; // Đã loại bỏ
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["SuccessMessage"] = "Đăng ký thành công! Bạn đã được đăng nhập.";
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.PhoneNumberOrEmail,
                    model.Password,
                    isPersistent: false,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Đăng nhập thành công!";
                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản bị khóa. Vui lòng thử lại sau.");
                }
                else if (result.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "Đăng nhập không được phép. Vui lòng xác nhận email của bạn.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["SuccessMessage"] = "Bạn đã đăng xuất.";
            return RedirectToAction("Index", "Home");
        }
    }
}
