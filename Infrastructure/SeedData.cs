using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;
using Tradewyk.Domain.Rules;

namespace Tradewyk.Infrastructure
{
    public static class SeedData
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            if (!await context.Users.AnyAsync(u => u.Email == "admin@tradewyk.com"))
            {
                var admin = new User
                {
                    Email = "admin@tradewyk.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Tradewyk@Admin123"),
                    FullName = "Admin",
                    Role = UserRoles.Admin,
                    CreatedAt = DateTime.UtcNow
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }

            if (!await context.ProductCategories.AnyAsync())
            {
                var productCategories = new List<ProductCategory>
                {
                    new() { Name = "Electronics", Description = "Gadgets, devices, and electronic accessories" },
                    new() { Name = "Fashion", Description = "Clothing, shoes, and accessories" },
                    new() { Name = "Home and Kitchen", Description = "Home decor, kitchenware, and appliances" },
                    new() { Name = "Sports and Fitness", Description = "Sports equipment and fitness gear" },
                    new() { Name = "Toys & Games", Description = "Toys, board games, and entertainment" },
                    new() { Name = "Jewelry & Accessories", Description = "Jewelry, watches, and fashion accessories" }
                };
                context.ProductCategories.AddRange(productCategories);
                await context.SaveChangesAsync();
            }

            if (!await context.ServiceCategories.AnyAsync())
            {
                var serviceCategories = new List<ServiceCategory>
                {
                    new() { Name = "Graphic Designing" },
                    new() { Name = "Web Development" },
                    new() { Name = "Photography" },
                    new() { Name = "Home Services" },
                    new() { Name = "Tutoring" },
                    new() { Name = "Content Writing" },
                    new() { Name = "Digital Marketing" },
                    new() { Name = "Video Editing" }
                };
                context.ServiceCategories.AddRange(serviceCategories);
                await context.SaveChangesAsync();
            }

            if (!await context.Services.AnyAsync())
            {
                var scList = await context.ServiceCategories.ToListAsync();
                var services = new List<Service>();

                foreach (var sc in scList)
                {
                    services.Add(new Service
                    {
                        Name = sc.Name,
                        Description = $"{sc.Name} services",
                        ServiceCategoryId = sc.Id
                    });
                }

                context.Services.AddRange(services);
                await context.SaveChangesAsync();
            }
        }
    }
}
