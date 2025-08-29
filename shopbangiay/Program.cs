using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using shopbangiay.Data; // THAY THẾ bằng namespace thực tế của Data layer của bạn
using shopbangiay.Models; // THAY THẾ bằng namespace thực tế của Models của bạn
using Newtonsoft.Json; // Cần thiết cho SessionExtensions
using shopbangiay.Extensions; // RẤT QUAN TRỌNG: Thêm dòng này để sử dụng SetObject/GetObject

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối cơ sở dữ liệu
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Thêm dịch vụ Identity và CẤU HÌNH VAI TRÒ (Sử dụng IdentityUser mặc định)
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() // RẤT QUAN TRỌNG: Dòng này thêm dịch vụ Role vào Identity
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Cấu hình dịch vụ Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Thời gian session hết hạn sau 30 phút không hoạt động
    options.Cookie.HttpOnly = true; // Chỉ cho phép cookie được truy cập qua HTTP, không phải JavaScript
    options.Cookie.IsEssential = true; // Đánh dấu cookie session là cần thiết để hoạt động
});

var app = builder.Build();

// LOGIC SEEDING VAI TRÒ VÀ NGƯỜI DÙNG ADMIN
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // 1. Kiểm tra và tạo vai trò "Admin" nếu chưa tồn tại
        const string adminRoleName = "Admin";
        if (!await roleManager.RoleExistsAsync(adminRoleName))
        {
            await roleManager.CreateAsync(new IdentityRole(adminRoleName));
        }

        // 2. Tạo người dùng Admin mặc định nếu chưa tồn tại
        var adminEmail = "admin@example.com"; // Email Admin mặc định
        var adminPassword = "AdminPassword123!"; // Mật khẩu Admin mặc định (HÃY ĐỔI MẬT KHẨU MẠNH HƠN TRONG MÔI TRƯỜNG THỰC TẾ)

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser // Sử dụng IdentityUser mặc định
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true // Đặt thành true để không yêu cầu xác nhận email cho tài khoản Admin ban đầu
            };
            var createAdminUserResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (createAdminUserResult.Succeeded)
            {
                // 3. Gán vai trò "Admin" cho người dùng này
                await userManager.AddToRoleAsync(adminUser, adminRoleName);
            }
            else
            {
                // Xử lý lỗi nếu tạo người dùng Admin không thành công
                Console.WriteLine($"Error creating admin user: {string.Join(", ", createAdminUserResult.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // Kiểm tra xem người dùng Admin hiện có đã có vai trò Admin chưa
            if (!await userManager.IsInRoleAsync(adminUser, adminRoleName))
            {
                await userManager.AddToRoleAsync(adminUser, adminRoleName);
            }
        }
    }
    catch (Exception ex)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database with roles and admin user.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.UseMigrationsEndPoint(); // LOẠI BỎ nếu không có Dev DB Errors Page
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization(); // Phải đứng sau UseRouting

// Sử dụng Session middleware
app.UseSession(); // RẤT QUAN TRỌNG: Thêm dòng này SAU UseRouting và UseAuthorization

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
