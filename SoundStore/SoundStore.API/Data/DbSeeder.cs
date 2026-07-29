using Microsoft.AspNetCore.Identity;
using SoundStore.API.Data;
using SoundStore.API.Models;

namespace SoundStore.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedCategoriesAsync(context);
        await SeedBrandsAsync(context);
        await SeedProductsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!await roleManager.RoleExistsAsync("Customer"))
            await roleManager.CreateAsync(new IdentityRole("Customer"));
    }

    private static async Task SeedUsersAsync(UserManager<User> userManager)
    {
        if (await userManager.FindByEmailAsync("admin@soundstore.com") == null)
        {
            var admin = new User
            {
                UserName = "admin@soundstore.com",
                Email = "admin@soundstore.com",
                FirstName = "Admin",
                LastName = "SoundStore",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (await userManager.FindByEmailAsync("customer@soundstore.com") == null)
        {
            var customer = new User
            {
                UserName = "customer@soundstore.com",
                Email = "customer@soundstore.com",
                FirstName = "John",
                LastName = "Doe",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(customer, "Customer@123");
            await userManager.AddToRoleAsync(customer, "Customer");
        }
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (context.Categories.Any()) return;

        var categories = new List<Category>
        {
            new() { Name = "Headphones", Description = "Over-ear and on-ear headphones for immersive audio", ImageUrl = "/images/categories/headphones.jpg" },
            new() { Name = "Earphones", Description = "In-ear monitors and earphones for portable listening", ImageUrl = "/images/categories/earphones.jpg" },
            new() { Name = "Wireless Earbuds", Description = "True wireless earbuds with Bluetooth connectivity", ImageUrl = "/images/categories/wireless-earbuds.jpg" },
            new() { Name = "Speakers", Description = "Portable and home speakers for every occasion", ImageUrl = "/images/categories/speakers.jpg" },
            new() { Name = "Microphones", Description = "Studio and streaming microphones for content creators", ImageUrl = "/images/categories/microphones.jpg" },
            new() { Name = "Gaming Headsets", Description = "Headsets designed for competitive gaming", ImageUrl = "/images/categories/gaming-headsets.jpg" },
            new() { Name = "Audio Accessories", Description = "Cables, stands, cases and more", ImageUrl = "/images/categories/accessories.jpg" },
            new() { Name = "Audio Cables", Description = "High-quality audio cables and connectors", ImageUrl = "/images/categories/cables.jpg" }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedBrandsAsync(ApplicationDbContext context)
    {
        if (context.Brands.Any()) return;

        var brands = new List<Brand>
        {
            new() { Name = "Sony", Description = "Premium audio equipment manufacturer", LogoUrl = "/images/brands/sony.svg" },
            new() { Name = "JBL", Description = "Professional audio solutions", LogoUrl = "/images/brands/jbl.svg" },
            new() { Name = "Bose", Description = "Innovative audio technology", LogoUrl = "/images/brands/bose.svg" },
            new() { Name = "Sennheiser", Description = "German audio excellence", LogoUrl = "/images/brands/sennheiser.svg" },
            new() { Name = "Audio-Technica", Description = "Professional audio equipment", LogoUrl = "/images/brands/audiotechnica.svg" },
            new() { Name = "Beats", Description = "Premium sound and style", LogoUrl = "/images/brands/beats.svg" },
            new() { Name = "Shure", Description = "Legendary microphone quality", LogoUrl = "/images/brands/shure.svg" },
            new() { Name = "Samsung", Description = "Innovative audio solutions", LogoUrl = "/images/brands/samsung.svg" }
        };

        await context.Brands.AddRangeAsync(brands);
        await context.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(ApplicationDbContext context)
    {
        if (context.Products.Any()) return;

        var categories = context.Categories.ToList();
        var brands = context.Brands.ToList();

        var products = new List<Product>
        {
            new() { Name = "Sony WH-1000XM5", Description = "Industry-leading noise cancellation with premium sound quality. Features 30-hour battery life, multipoint connection, and crystal-clear hands-free calling.", Price = 349.99m, CompareAtPrice = 399.99m, StockQuantity = 50, Sku = "SON-WH1000XM5", IsFeatured = true, IsActive = true, CategoryId = categories[0].Id, BrandId = brands[0].Id },
            new() { Name = "JBL Tune 760NC", Description = "Wireless over-ear headphones with active noise cancelling. Lightweight and foldable design perfect for travel.", Price = 79.99m, CompareAtPrice = 99.99m, StockQuantity = 100, Sku = "JBL-TUNE760NC", IsFeatured = true, IsActive = true, CategoryId = categories[0].Id, BrandId = brands[1].Id },
            new() { Name = "Bose QuietComfort Ultra", Description = "Spatial audio and world-class noise cancellation. Immersive sound experience with CustomTune technology.", Price = 429.99m, StockQuantity = 30, Sku = "BOS-QCULTRA", IsFeatured = true, IsActive = true, CategoryId = categories[0].Id, BrandId = brands[2].Id },
            new() { Name = "Sony WF-1000XM5", Description = "The best truly wireless noise cancelling earbuds. Compact design, exceptional sound, and crystal-clear calls.", Price = 299.99m, CompareAtPrice = 349.99m, StockQuantity = 45, Sku = "SON-WF1000XM5", IsFeatured = true, IsActive = true, CategoryId = categories[2].Id, BrandId = brands[0].Id },
            new() { Name = "JBL Tour Pro 2", Description = "True wireless earbuds with smart charging case. Adaptive noise cancelling and Personi-Fi 2.0 sound.", Price = 249.99m, StockQuantity = 60, Sku = "JBL-TOURPRO2", IsActive = true, CategoryId = categories[2].Id, BrandId = brands[1].Id },
            new() { Name = "Samsung Galaxy Buds3 Pro", Description = "Premium true wireless earbuds with intelligent ANC. Seamless Samsung ecosystem integration.", Price = 229.99m, CompareAtPrice = 249.99m, StockQuantity = 75, Sku = "SAM-BUDS3PRO", IsFeatured = true, IsActive = true, CategoryId = categories[2].Id, BrandId = brands[7].Id },
            new() { Name = "JBL Flip 6", Description = "Portable Bluetooth speaker with bold JBL Original Pro Sound. IP67 waterproof and dustproof.", Price = 129.99m, CompareAtPrice = 149.99m, StockQuantity = 80, Sku = "JBL-FLIP6", IsActive = true, CategoryId = categories[3].Id, BrandId = brands[1].Id },
            new() { Name = "Bose SoundLink Max", Description = "Powerful portable speaker with deep bass. Durable design with 20-hour battery life.", Price = 399.99m, StockQuantity = 25, Sku = "BOS-SLMAX", IsActive = true, CategoryId = categories[3].Id, BrandId = brands[2].Id },
            new() { Name = "Shure SM7B", Description = "Industry-standard dynamic microphone for broadcast, podcasting, and recording. Smooth, flat, wide-range frequency response.", Price = 399.99m, StockQuantity = 20, Sku = "SHU-SM7B", IsFeatured = true, IsActive = true, CategoryId = categories[4].Id, BrandId = brands[6].Id },
            new() { Name = "Audio-Technica AT2020", Description = "Cardioid condenser microphone ideal for project/home-studio applications. High SPL handling and wide dynamic range.", Price = 99.99m, CompareAtPrice = 119.99m, StockQuantity = 40, Sku = "AT-AT2020", IsActive = true, CategoryId = categories[4].Id, BrandId = brands[4].Id },
            new() { Name = "Sennheiser GSP 670", Description = "Wireless gaming headset with exceptional comfort and broadcast-quality microphone. Low-latency connection.", Price = 249.99m, StockQuantity = 35, Sku = "SEN-GSP670", IsActive = true, CategoryId = categories[5].Id, BrandId = brands[3].Id },
            new() { Name = "Beats Studio Buds +", Description = "True wireless noise cancelling earbuds with rich, immersive sound. Active Noise Cancelling and Transparency mode.", Price = 169.99m, CompareAtPrice = 179.99m, StockQuantity = 65, Sku = "BEA-STUDIOBUDSP", IsActive = true, CategoryId = categories[2].Id, BrandId = brands[5].Id },
            new() { Name = "Sony LinkBuds S", Description = "Ultra-small and light truly wireless earbuds. Noise cancelling and ambient sound mode.", Price = 199.99m, StockQuantity = 55, Sku = "SON-LINKBUDSS", IsActive = true, CategoryId = categories[2].Id, BrandId = brands[0].Id },
            new() { Name = "Sennheiser IE 600", Description = "Audiophile-grade in-ear headphones with amorphous zirconium housing. Exceptionally neutral sound with fast bass.", Price = 699.99m, StockQuantity = 10, Sku = "SEN-IE600", IsActive = true, CategoryId = categories[1].Id, BrandId = brands[3].Id },
            new() { Name = "Audio-Technica M50xBT2", Description = "Wireless over-ear headphones with studio-quality sound. 50-hour battery life and multipoint pairing.", Price = 199.99m, StockQuantity = 40, Sku = "AT-M50XBT2", IsActive = true, CategoryId = categories[0].Id, BrandId = brands[4].Id },
            new() { Name = "JBL Charge 5", Description = "Portable Bluetooth speaker with powerful JBL Original Pro Sound and built-in powerbank.", Price = 179.99m, StockQuantity = 55, Sku = "JBL-CHARGE5", IsActive = true, CategoryId = categories[3].Id, BrandId = brands[1].Id },
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        foreach (var product in products)
        {
            var images = new List<ProductImage>
            {
                new() { ProductId = product.Id, Url = $"/images/products/{product.Sku?.ToLower()}-1.jpg", AltText = $"{product.Name} - Main", IsPrimary = true, SortOrder = 1 },
                new() { ProductId = product.Id, Url = $"/images/products/{product.Sku?.ToLower()}-2.jpg", AltText = $"{product.Name} - Angle", SortOrder = 2 },
                new() { ProductId = product.Id, Url = $"/images/products/{product.Sku?.ToLower()}-3.jpg", AltText = $"{product.Name} - Detail", SortOrder = 3 }
            };
            await context.ProductImages.AddRangeAsync(images);
        }
        await context.SaveChangesAsync();
    }
}
