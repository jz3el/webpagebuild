using SoundStore.API.DTOs;

namespace SoundStore.API.Interfaces;

public interface IAdminService
{
    Task<DashboardDto> GetDashboardAsync();
}

public class DashboardDto
{
    public int TotalSales { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalProducts { get; set; }
    public int TotalUsers { get; set; }
    public int TotalOrders { get; set; }
    public List<MonthlySalesDto> MonthlySales { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<OrderDto> RecentOrders { get; set; } = new();
    public List<ProductListItemDto> LowStockProducts { get; set; } = new();
}

public class MonthlySalesDto
{
    public string Month { get; set; } = string.Empty;
    public int Orders { get; set; }
    public decimal Revenue { get; set; }
}

public class TopProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}
