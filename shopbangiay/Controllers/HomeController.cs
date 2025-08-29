using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using shopbangiay.Models; // Đảm bảo namespace của ErrorViewModel
using shopbangiay.Data; // Cần thiết để truy cập ApplicationDbContext
using Microsoft.EntityFrameworkCore; // Cần thiết để sử dụng ToListAsync

namespace shopbangiay.Controllers // Đảm bảo namespace này khớp với project của bạn
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db; // Khai báo ApplicationDbContext

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db) // Tiêm ApplicationDbContext vào constructor
        {
            _logger = logger;
            _db = db; // Gán _db đã tiêm
        }

        // Action Index sẽ lấy danh sách sản phẩm và truyền vào View
        public async Task<IActionResult> Index()
        {
            var shoes = await _db.Shoes.ToListAsync(); // Lấy tất cả sản phẩm giày từ database
            return View(shoes); // Truyền danh sách giày vào View
        }

        // Action Privacy đã được xóa

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
