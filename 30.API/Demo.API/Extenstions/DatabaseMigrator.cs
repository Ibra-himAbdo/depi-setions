using Dome.Core.Entities;
using Dome.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo.API.Extenstions
{
    public static class DatabaseMigrator
    {
        private const int TargetTodoItemsCount = 10_000;
        private const int SeedBatchSize = 1_000;

        private static readonly string[] DefaultRoles = ["Admin", "User"];

        private static readonly string[] DummyTitles =
        [
            "Buy groceries",
            "Review pull request",
            "Prepare weekly report",
            "Call the client",
            "Fix login bug",
            "Write unit tests",
            "Update documentation",
            "Plan sprint tasks",
            "Refactor repository layer",
            "Book dentist appointment"
        ];

        private static readonly string[] DummyDescriptions =
        [
            "Auto generated dummy task used for load testing.",
            "Sample todo item created by the database seeder.",
            "Random placeholder task for pagination testing.",
            "Dummy data entry created on application startup.",
            "Generated task to fill the TodoItems table."
        ];

        private static readonly Category[] Categories =
        {
            new Category
            {
                Name = "Work",
                Desctription = "Tasks related to work and professional activities."
            },
            new Category
            {
                Name = "Personal",
                Desctription = "Personal tasks and daily activities."
            },
            new Category
            {
                Name = "Shopping",
                Desctription = "Shopping lists and things to purchase."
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
                await SeedRoles(roleManager, logger);
                await SeedDefaultUser(userManager, logger);
                await SeedTodoItems(context, logger);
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

        private static async Task SeedTodoItems(AppDbContext context, ILogger logger)
        {
            int existingCount = await context.TodoItems.CountAsync();

            if (existingCount >= TargetTodoItemsCount)
            {
                logger.LogInformation("Skipped seeding TodoItems. Existing count {Count} already reached {Target}.",
                    existingCount, TargetTodoItemsCount);
                return;
            }

            List<int> categoryIds = await context.Categories
                .AsNoTracking()
                .Select(c => c.Id)
                .ToListAsync();

            if (categoryIds.Count == 0)
            {
                logger.LogWarning("Skipped seeding TodoItems because no categories were found.");
                return;
            }

            int itemsToCreate = TargetTodoItemsCount - existingCount;
            DateTime now = DateTime.UtcNow;

            logger.LogInformation("Seeding {Count} dummy TodoItems with batch size {BatchSize} to reach {Target} items.",
                itemsToCreate, SeedBatchSize, TargetTodoItemsCount);

            for (int created = 0; created < itemsToCreate; created += SeedBatchSize)
            {
                int batchCount = Math.Min(SeedBatchSize, itemsToCreate - created);
                List<TodoItem> batch = new(batchCount);

                for (int i = 0; i < batchCount; i++)
                {
                    int index = created + i;
                    int number = existingCount + index + 1;

                    string title = $"{DummyTitles[index % DummyTitles.Length]} #{number}";

                    batch.Add(new TodoItem
                    {
                        Title = title,
                        NormalizedTitle = title.ToUpper(),
                        Description = $"{DummyDescriptions[index % DummyDescriptions.Length]} (item {number})",
                        IsCompleted = index % 3 == 0,
                        DueDate = now.Date.AddDays(index % 60 - 30),
                        CreatedAt = now.AddMinutes(-index),
                        CategoryId = categoryIds[index % categoryIds.Count]
                    });
                }

                await context.TodoItems.AddRangeAsync(batch);
                await context.SaveChangesAsync();

                // detach the batch so the change tracker does not hold 10K entities in memory
                context.ChangeTracker.Clear();
            }

            logger.LogInformation("Finished seeding dummy TodoItems. Total TodoItems count is now {Count}.",
                await context.TodoItems.CountAsync());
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