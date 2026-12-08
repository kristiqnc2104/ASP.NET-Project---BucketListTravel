using BucketListTravel.Common;
using BucketListTravel.Common.Enums;
using BucketListTravel.Data.Models;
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
            var dbContext = serviceProvider.GetRequiredService<BucketListTravelDbContext>();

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

            string demoUserName = configuration["UserSeed:UserName"] ?? RoleConstants.DefaultUserUserName;
            string demoUserEmail = configuration["UserSeed:Email"] ?? RoleConstants.DefaultUserEmail;
            string demoUserPassword = configuration["UserSeed:Password"] ?? RoleConstants.DefaultUserPassword;

            IdentityUser? demoUser = await userManager.FindByEmailAsync(demoUserEmail);

            if (demoUser == null)
            {
                demoUser = new IdentityUser
                {
                    UserName = demoUserName,
                    Email = demoUserEmail,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager.CreateAsync(demoUser, demoUserPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(demoUser, RoleConstants.UserRoleName);
                }
                else
                {
                    demoUser = null;
                }
            }
            else if (!await userManager.IsInRoleAsync(demoUser, RoleConstants.UserRoleName))
            {
                await userManager.AddToRoleAsync(demoUser, RoleConstants.UserRoleName);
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

            if (demoUser != null)
            {
                await SeedDemoUserDataAsync(dbContext, demoUser.Id);
            }
        }

        private static async Task SeedDemoUserDataAsync(BucketListTravelDbContext dbContext, string demoUserId)
        {
            bool hasAnyReviews = await dbContext.Reviews.IgnoreQueryFilters().AnyAsync();
            bool hasAnyBucketListEntries = await dbContext.BucketListEntries.IgnoreQueryFilters().AnyAsync();

            if (hasAnyReviews || hasAnyBucketListEntries)
            {
                return;
            }

            int[] targetDestinationIds = { 1, 3, 7 };
            HashSet<int> existingIds = (await dbContext.Destinations
                .Where(d => targetDestinationIds.Contains(d.Id))
                .Select(d => d.Id)
                .ToListAsync())
                .ToHashSet();

            if (existingIds.Count == 0)
            {
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (existingIds.Contains(1))
            {
                dbContext.Reviews.Add(new Review
                {
                    DestinationId = 1,
                    AuthorId = demoUserId,
                    Rating = 5,
                    Comment = "Unforgettable sunset views from Oia and great local seafood by the caldera.",
                    CreatedOn = now.AddDays(-12)
                });

                dbContext.BucketListEntries.Add(new BucketListEntry
                {
                    DestinationId = 1,
                    UserId = demoUserId,
                    Status = VisitStatus.Visited,
                    Notes = "Stayed in Fira and hiked the scenic trail to Oia.",
                    DateAdded = now.AddDays(-20),
                    ChecklistItems = new List<ChecklistItem>
                    {
                        new ChecklistItem
                        {
                            Title = "Book ferry tickets from Piraeus",
                            IsCompleted = true
                        },
                        new ChecklistItem
                        {
                            Title = "Pack comfortable shoes for the caldera trail",
                            IsCompleted = true
                        }
                    }
                });
            }

            if (existingIds.Contains(7))
            {
                dbContext.Reviews.Add(new Review
                {
                    DestinationId = 7,
                    AuthorId = demoUserId,
                    Rating = 5,
                    Comment = "Peaceful temple grounds, walkable neighborhoods, and great food around Nishiki Market.",
                    CreatedOn = now.AddDays(-7)
                });

                dbContext.BucketListEntries.Add(new BucketListEntry
                {
                    DestinationId = 7,
                    UserId = demoUserId,
                    Status = VisitStatus.Planned,
                    PlannedDate = now.Date.AddMonths(3),
                    Notes = "Plan 5 days around Arashiyama, Fushimi Inari, and Gion.",
                    DateAdded = now.AddDays(-5),
                    ChecklistItems = new List<ChecklistItem>
                    {
                        new ChecklistItem
                        {
                            Title = "Book round-trip flights to Kansai Airport",
                            IsCompleted = true
                        },
                        new ChecklistItem
                        {
                            Title = "Reserve ryokan stay near Gion",
                            IsCompleted = false
                        },
                        new ChecklistItem
                        {
                            Title = "Order Japan Rail Pass and pocket Wi-Fi",
                            IsCompleted = false
                        }
                    }
                });
            }

            if (existingIds.Contains(3))
            {
                dbContext.Reviews.Add(new Review
                {
                    DestinationId = 3,
                    AuthorId = demoUserId,
                    Rating = 4,
                    Comment = "Lake Louise and Moraine Lake live up to the photos. Arrive early in the morning to avoid crowds.",
                    CreatedOn = now.AddDays(-3)
                });
            }

            await dbContext.SaveChangesAsync();
        }
    }
}

