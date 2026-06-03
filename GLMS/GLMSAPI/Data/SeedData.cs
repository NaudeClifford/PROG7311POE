using GLMSAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GLMSAPI.Data
{
    public static class SeedData
    {
        public static async Task Initialize(
            IServiceProvider serviceProvider,
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            RoleManager<IdentityRole> roleManager)
        {
            await context.Database.MigrateAsync();

            // ROLES
            string[] roles = { "Admin", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // USERS + CLIENTS
            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Administrator"
                };

                await userManager.CreateAsync(adminUser, "Admin@123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            var clientEmail = "client@gmail.com";
            var clientUser = await userManager.FindByEmailAsync(clientEmail);

            if (clientUser == null)
            {
                clientUser = new ApplicationUser
                {
                    UserName = clientEmail,
                    Email = clientEmail,
                    FullName = "Client User"
                };

                await userManager.CreateAsync(clientUser, "Client@123!");
                await userManager.AddToRoleAsync(clientUser, "Client");
            }

            if (!await context.Clients.AnyAsync(c => c.UserId == clientUser.Id))
            {
                context.Clients.Add(new Client
                {
                    UserId = clientUser.Id,
                    Name = "Client Company"
                });

                await context.SaveChangesAsync();
            }
        }
    }
}