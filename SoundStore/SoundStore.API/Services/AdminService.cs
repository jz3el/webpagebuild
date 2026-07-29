using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;

    public AdminService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var totalSales = await _context.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .CountAsync();

        var totalRevenue = await _context.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => o.Total);

        var totalProducts = await _context.Products.CountAsync();
        var totalUsers = await _context.Users.CountAsync();
        var totalOrders = await _context.Orders.CountAsync();

        var monthlySales = await _context.Orders
            .Where(o => o.Status != OrderStatus.Cancelled && o.CreatedAt >= DateTime.UtcNow.AddMonths(-6))
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .Select(g => new MonthlySalesDto
            {
                Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                Orders = g.Count(),
                Revenue = g.Sum(o => o.Total)
            })
            .OrderBy(m => m.Month)
            .ToListAsync();

        var topProducts = await _context.OrderItems
            .Include(oi => oi.Product).ThenInclude(p => p.Images)
            .Where(oi => oi.Order.Status != OrderStatus.Cancelled)
            .GroupBy(oi => oi.ProductId)
            .Select(g => new TopProductDto
            {
                ProductId = g.Key,
                ProductName = g.First().Product.Name,
                ImageUrl = g.First().Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                UnitsSold = g.Sum(oi => oi.Quantity),
                Revenue = g.Sum(oi => oi.TotalPrice)
            })
            .OrderByDescending(p => p.UnitsSold)
            .Take(5)
            .ToListAsync();

        var recentOrders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.Images)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Subtotal = o.Subtotal,
                ShippingCost = o.ShippingCost,
                Tax = o.Tax,
                Total = o.Total,
                Status = o.Status.ToString(),
                CustomerName = o.User.FirstName + " " + o.User.LastName,
                CustomerEmail = o.User.Email ?? "",
                CreatedAt = o.CreatedAt,
                ShippingAddress = new AddressDto
                {
                    Id = o.ShippingAddress.Id,
                    FullName = o.ShippingAddress.FullName,
                    City = o.ShippingAddress.City,
                    State = o.ShippingAddress.State
                },
                BillingAddress = new AddressDto
                {
                    Id = o.BillingAddress.Id,
                    FullName = o.BillingAddress.FullName,
                    City = o.BillingAddress.City,
                    State = o.BillingAddress.State
                }
            })
            .ToListAsync();

        var lowStockProducts = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.StockQuantity <= 10)
            .OrderBy(p => p.StockQuantity)
            .Take(10)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                IsFeatured = p.IsFeatured
            })
            .ToListAsync();

        return new DashboardDto
        {
            TotalSales = totalSales,
            TotalRevenue = totalRevenue,
            TotalProducts = totalProducts,
            TotalUsers = totalUsers,
            TotalOrders = totalOrders,
            MonthlySales = monthlySales,
            TopProducts = topProducts,
            RecentOrders = recentOrders,
            LowStockProducts = lowStockProducts
        };
    }
}
