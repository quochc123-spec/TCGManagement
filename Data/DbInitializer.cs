using TCGManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace TCGManagement.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // 1. Tạo dữ liệu mẫu CardSet
            if (!context.CardSets.Any())
            {
                context.CardSets.AddRange(
                    new CardSet { Name = "Legend of Blue Eyes", Code = "LOB", ReleaseDate = new DateTime(2002, 3, 8) },
                    new CardSet { Name = "Scarlet & Violet Base", Code = "SV01", ReleaseDate = new DateTime(2023, 3, 31) },
                    new CardSet { Name = "Starter Deck 2026", Code = "SD26", ReleaseDate = new DateTime(2026, 1, 15) }
                );
                await context.SaveChangesAsync();
            }

            // 2. Tạo Roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 3. Tạo tài khoản Admin mặc định
            var adminUserName = "admin@123";
            var admin = await userManager.FindByNameAsync(adminUserName);
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminUserName,
                    Email = adminUserName,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "admin123");
            }
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
