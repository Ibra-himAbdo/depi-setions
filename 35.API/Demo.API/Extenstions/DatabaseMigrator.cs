using Demo.Core.Entities;
using Demo.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo.API.Extenstions
{
    public static class DatabaseMigrator
    {
        private static readonly string[] DefaultRoles = ["Admin", "User"];

        private static readonly Category[] Categories =
        {
            new Category
            {
                Name = "Work",
                Description = "Tasks related to work and professional activities."
            },
            new Category
            {
                Name = "Personal",
                Description = "Personal tasks and daily activities."
            },
            new Category
            {
                Name = "Shopping",
                Description = "Shopping lists and things to purchase."
            }
        };

        public static async Task MigrateDatabase(this WebApplication application)
        {
            using IServiceScope scope = application.Services.CreateScope();
            AppDbContext context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<AppUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            ILogger<Program> logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            try
            {
                await context.Database.MigrateAsync();

                await SeedCategories(context);
                await SeedTodoItems(context);
                await SeedRoles(roleManager, logger);
                await SeedDefaultUser(userManager, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                Console.Error.WriteLine(ex);
            }
        }

        private static async Task SeedCategories(AppDbContext context)
        {
            if (await context.Categories.CountAsync() == 0)
            {
                await context.Categories.AddRangeAsync(Categories);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedTodoItems(AppDbContext context)
        {
            if (await context.TodoItems.AnyAsync()) return;

            int[] categoryIds = await context.Categories
                .Select(category => category.Id)
                .ToArrayAsync();

            const int totalItems = 10_000;
            const int batchSize = 500;
            DateTime createdAt = DateTime.UtcNow;

            await using var transaction = await context.Database.BeginTransactionAsync();
            for (int start = 0; start < totalItems; start += batchSize)
            {
                var items = Enumerable.Range(start + 1, Math.Min(batchSize, totalItems - start))
                    .Select(number =>
                    {
                        string title = $"Todo item {number}";
                        return new TodoItem
                        {
                            Title = title,
                            NoramlizedTitle = title.ToUpper(),
                            Description = $"Sample description for todo item {number}.",
                            CreatedAt = createdAt,
                            CategoryId = categoryIds[(number - 1) % categoryIds.Length]
                        };
                    });

                context.TodoItems.AddRange(items);
                await context.SaveChangesAsync();
                context.ChangeTracker.Clear();
            }
            await transaction.CommitAsync();
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            foreach (string role in DefaultRoles)
            {
                if (await roleManager.RoleExistsAsync(role)) continue;

                IdentityResult result = await roleManager.CreateAsync(new IdentityRole(role));

                if (!result.Succeeded)
                {
                    logger.LogError("Failed to seed role {Role}: {Errors}", role,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        private static async Task SeedDefaultUser(UserManager<AppUser> userManager, ILogger logger)
        {
            const string email = "admin@demo.com";
            const string username = "admin";
            const string password = "Admin@123";

            AppUser? user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new AppUser
                {
                    FullName = "Admin",
                    Email = email,
                    UserName = username,
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    logger.LogError("Failed to seed default user: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }

            IList<string> currentRoles = await userManager.GetRolesAsync(user);
            string[] rolesToAdd = DefaultRoles.Except(currentRoles).ToArray();

            if (rolesToAdd.Length == 0) return;

            IdentityResult addToRolesResult = await userManager.AddToRolesAsync(user, rolesToAdd);

            if (!addToRolesResult.Succeeded)
            {
                logger.LogError("Failed to add roles to default user: {Errors}",
                    string.Join(", ", addToRolesResult.Errors.Select(e => e.Description)));
            }
        }
    }
}