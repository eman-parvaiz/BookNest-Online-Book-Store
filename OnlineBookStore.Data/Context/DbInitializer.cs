using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineBookStore.Models.Entities;

namespace OnlineBookStore.Data.Context;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<ApplicationDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        await context.Database.MigrateAsync();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = "admin@bookstore.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Administrator",
                PhoneNumber = "03000000000",
                City = "Karachi"
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
            else
            {
                logger.LogError("Admin seed failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "Programming", Description = "Programming languages and software craft" },
                new Category { Name = "Database", Description = "Database systems and data management" },
                new Category { Name = "AI", Description = "Artificial intelligence and machine learning" },
                new Category { Name = "Networking", Description = "Computer networking and security" },
                new Category { Name = "Software Engineering", Description = "Architecture, testing, and project delivery" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Books.AnyAsync())
        {
            var categoryIds = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.CategoryId);
            context.Books.AddRange(GetBooks(categoryIds));
            await context.SaveChangesAsync();
        }
    }

    private static IEnumerable<Book> GetBooks(IReadOnlyDictionary<string, int> categoryIds) =>
    [
        new Book { Title = "C# 12 in Depth", Author = "Nadia Khan", ISBN = "9780000001001", CategoryId = categoryIds["Programming"], Price = 49.99m, StockQuantity = 25, PublishedDate = new DateTime(2024, 2, 12), CoverImageUrl = "/images/book-programming-1.svg", Description = "A practical guide to modern C# language features, LINQ, async programming, and clean application design." },
        new Book { Title = "ASP.NET Core MVC Workshop", Author = "Bilal Ahmed", ISBN = "9780000001002", CategoryId = categoryIds["Programming"], Price = 54.50m, StockQuantity = 18, PublishedDate = new DateTime(2024, 5, 8), CoverImageUrl = "/images/book-programming-2.svg", Description = "Build maintainable MVC applications with routing, validation, Identity, EF Core, and Bootstrap-based user interfaces." },
        new Book { Title = "SQL Server for Developers", Author = "Sarah Malik", ISBN = "9780000001003", CategoryId = categoryIds["Database"], Price = 44.00m, StockQuantity = 30, PublishedDate = new DateTime(2023, 9, 10), CoverImageUrl = "/images/book-database-1.svg", Description = "Covers relational design, indexes, stored procedures, transactions, and performance tuning for SQL Server." },
        new Book { Title = "Entity Framework Core Recipes", Author = "Hamza Noor", ISBN = "9780000001004", CategoryId = categoryIds["Database"], Price = 39.75m, StockQuantity = 22, PublishedDate = new DateTime(2024, 1, 20), CoverImageUrl = "/images/book-database-2.svg", Description = "Hands-on recipes for Code First modeling, migrations, relationships, queries, and seeding with EF Core." },
        new Book { Title = "Machine Learning Foundations", Author = "Ayesha Qureshi", ISBN = "9780000001005", CategoryId = categoryIds["AI"], Price = 59.99m, StockQuantity = 14, PublishedDate = new DateTime(2023, 11, 4), CoverImageUrl = "/images/book-ai-1.svg", Description = "An accessible introduction to supervised learning, evaluation, feature engineering, and deployment concepts." },
        new Book { Title = "Practical AI Systems", Author = "Omar Siddiqui", ISBN = "9780000001006", CategoryId = categoryIds["AI"], Price = 64.25m, StockQuantity = 12, PublishedDate = new DateTime(2024, 3, 15), CoverImageUrl = "/images/book-ai-2.svg", Description = "Design AI-enabled products using data pipelines, model monitoring, ethics, and resilient application integration." },
        new Book { Title = "Computer Networks Illustrated", Author = "Mehwish Ali", ISBN = "9780000001007", CategoryId = categoryIds["Networking"], Price = 41.20m, StockQuantity = 28, PublishedDate = new DateTime(2022, 8, 2), CoverImageUrl = "/images/book-networking-1.svg", Description = "A visual guide to TCP/IP, routing, DNS, HTTP, TLS, firewalls, and network troubleshooting." },
        new Book { Title = "Network Security Essentials", Author = "Danish Raza", ISBN = "9780000001008", CategoryId = categoryIds["Networking"], Price = 47.80m, StockQuantity = 19, PublishedDate = new DateTime(2023, 6, 18), CoverImageUrl = "/images/book-networking-2.svg", Description = "Learn practical defenses for authentication, encryption, secure transport, logging, and incident response." },
        new Book { Title = "Clean Software Engineering", Author = "Zara Hussain", ISBN = "9780000001009", CategoryId = categoryIds["Software Engineering"], Price = 52.00m, StockQuantity = 16, PublishedDate = new DateTime(2024, 4, 5), CoverImageUrl = "/images/book-se-1.svg", Description = "A field guide to requirements, agile planning, testing, maintainability, reviews, and technical documentation." },
        new Book { Title = "Design Patterns with .NET", Author = "Usman Tariq", ISBN = "9780000001010", CategoryId = categoryIds["Software Engineering"], Price = 57.40m, StockQuantity = 20, PublishedDate = new DateTime(2024, 7, 1), CoverImageUrl = "/images/book-se-2.svg", Description = "Classic and modern design patterns explained with realistic .NET examples and tradeoffs." }
    ];
}
