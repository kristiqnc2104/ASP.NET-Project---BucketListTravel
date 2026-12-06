using BucketListTravel.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BucketListTravel.Data.Configurations
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { RoleConstants.AdministratorRoleName, RoleConstants.UserRoleName };

            foreach (string roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            string adminUserName = configuration["AdminSeed:UserName"] ?? RoleConstants.DefaultAdminUserName;
            string adminEmail = configuration["AdminSeed:Email"] ?? RoleConstants.DefaultAdminEmail;
            string adminPassword = configuration["AdminSeed:Password"] ?? RoleConstants.DefaultAdminPassword;

            IdentityUser? adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, RoleConstants.AdministratorRoleName);
                    await userManager.AddToRoleAsync(adminUser, RoleConstants.UserRoleName);
                }
            }
            else if (!await userManager.IsInRoleAsync(adminUser, RoleConstants.AdministratorRoleName))
            {
                await userManager.AddToRoleAsync(adminUser, RoleConstants.AdministratorRoleName);
            }

            // Ensure any pre-existing registered accounts also have at least the User role.
            var allUsers = await userManager.Users.ToListAsync();
            foreach (IdentityUser existingUser in allUsers)
            {
                var userRoles = await userManager.GetRolesAsync(existingUser);
                if (userRoles.Count == 0)
                {
                    await userManager.AddToRoleAsync(existingUser, RoleConstants.UserRoleName);
                }
            }
        }
    }
}

