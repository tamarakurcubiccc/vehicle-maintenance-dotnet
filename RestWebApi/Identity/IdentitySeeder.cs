using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace RestWebApi.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var context = services.GetRequiredService<MaintenanceContext>();

            // 1. roles
            foreach (var role in new[] { Roles.Admin, Roles.Mechanic })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. admin
            var adminEmail = configuration["SeedUsers:AdminEmail"]
                ?? throw new InvalidOperationException("SeedUsers:AdminEmail is missing.");
            var adminPassword = configuration["SeedUsers:AdminPassword"]
                ?? throw new InvalidOperationException("SeedUsers:AdminPassword is missing (user secrets).");

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
                await CreateUserAsync(userManager, admin, adminPassword, Roles.Admin);
            }

            
            var mechanicPassword = configuration["SeedUsers:MechanicPassword"]
                ?? throw new InvalidOperationException("SeedUsers:MechanicPassword is missing (user secrets).");

            var mechanics = await context.Mechanics
                .OrderBy(m => m.Id)
                .Take(2)
                .ToListAsync();

            foreach (var mechanic in mechanics)
            {
                if (await userManager.FindByEmailAsync(mechanic.Email) != null)
                {
                    continue;
                }

                var user = new ApplicationUser
                {
                    UserName = mechanic.Email,
                    Email = mechanic.Email,
                    MechanicId = mechanic.Id
                };
                await CreateUserAsync(userManager, user, mechanicPassword, Roles.Mechanic);
            }
        }

        private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager,
            ApplicationUser user, string password, string role)
        {
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Seeding user {user.Email} failed: " +
                    string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(user, role);
        }
    }
}