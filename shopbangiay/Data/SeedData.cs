using Microsoft.EntityFrameworkCore;
using shopbangiay.Models;

namespace shopbangiay.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Shoes.Any())
                {
                    return;
                }
                context.Shoes.AddRange(
              new Shoe
              {
                  Name = "Giày loafer da đen ",
                  Brand = "Loafer",
                  Price = 500000,
                  Size = "42",
                  Stock = 10,
                  ImageUrl = "/images/anhgiay1.jpg"
              },
              new Shoe
              {
                  Name = "Giày loafer da lộn xám",
                  Brand = "Loafer",
                  Price = 600000,
                  Size = "43",
                  Stock = 15,
                  ImageUrl = "/images/anhgiay5.jpg" 
              },
              new Shoe
              {
                  Name = "Mary Jane đế dày ",
                  Brand = "Mary Jane",
                  Price = 550000,
                  Size = "41",
                  Stock = 8,
                  ImageUrl = "/images/anhgiay6.jpg"
              }
          );
                await context.SaveChangesAsync();
            }
        }
    }
}