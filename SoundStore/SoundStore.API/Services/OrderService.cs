using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SoundStore.API.Common;
using SoundStore.API.Data;
using SoundStore.API.DTOs;
using SoundStore.API.Interfaces;
using SoundStore.API.Models;

namespace SoundStore.API.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly PricingSettings _pricing;

    public OrderService(ApplicationDbContext context, IOptions<PricingSettings> pricing)
    {
        _context = context;
        _pricing = pricing.Value;
    }

    public async Task<OrderDto> CreateOrderAsync(string userId, CreateOrderDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
            throw new ArgumentException("Cart is empty.");

        var shippingAddress = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == dto.ShippingAddressId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Shipping address not found.");

        var billingAddress = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == dto.BillingAddressId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Billing address not found.");

        foreach (var item in cartItems)
        {
            if (item.Product.StockQuantity < item.Quantity)
                throw new ArgumentException($"Insufficient stock for \"{item.Product.Name}\".");
        }

        foreach (var item in cartItems)
        {
            var updated = await _context.Products
                .Where(p => p.Id == item.ProductId && p.StockQuantity >= item.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    p => p.StockQuantity,
                    p => p.StockQuantity - item.Quantity));

            if (updated == 0)
                throw new ArgumentException($"Insufficient stock for \"{item.Product.Name}\".");
        }

        var subtotal = cartItems.Sum(c => c.Product.Price * c.Quantity);
        var shipping = subtotal >= _pricing.FreeShippingThreshold ? 0 : _pricing.ShippingFee;
        var tax = Math.Round(subtotal * _pricing.TaxRate, 2);
        var total = subtotal + shipping + tax;

        var order = new Models.Order
        {
            OrderNumber = $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            Subtotal = subtotal,
            ShippingCost = shipping,
            Tax = tax,
            Total = total,
            Status = Models.OrderStatus.Pending,
            Notes = dto.Notes,
            UserId = userId,
            ShippingAddressId = dto.ShippingAddressId,
            BillingAddressId = dto.BillingAddressId,
            OrderItems = cartItems.Select(c => new Models.OrderItem
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.Product.Price,
                TotalPrice = c.Product.Price * c.Quantity
            }).ToList()
        };

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetOrderByIdAsync(userId, order.Id) ?? throw new InvalidOperationException("Order could not be created.");
    }

    public async Task<OrderDto?> GetOrderByIdAsync(string userId, int orderId)
    {
        return await ProjectOrders(
                _context.Orders.Where(o => o.Id == orderId && o.UserId == userId))
            .FirstOrDefaultAsync();
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(string userId)
    {
        return await ProjectOrders(_context.Orders.Where(o => o.UserId == userId))
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<OrderDto> CancelOrderAsync(string userId, int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (order.Status != Models.OrderStatus.Pending && order.Status != Models.OrderStatus.Processing)
            throw new ArgumentException("Only pending or processing orders can be cancelled.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        order.Status = Models.OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        foreach (var item in order.OrderItems)
        {
            await _context.Products
                .Where(p => p.Id == item.ProductId)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    p => p.StockQuantity,
                    p => p.StockQuantity + item.Quantity));
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetOrderByIdAsync(userId, orderId) ?? throw new InvalidOperationException("Order not found.");
    }

    public async Task<PaginatedResult<OrderDto>> GetAllOrdersAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Orders.AsNoTracking();

        var totalCount = await query.CountAsync();
        var items = await ProjectOrders(query)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResult<OrderDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var order = await _context.Orders.FindAsync(orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!Enum.TryParse<Models.OrderStatus>(dto.Status, true, out var orderStatus))
            throw new ArgumentException("Invalid order status.");

        order.Status = orderStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await ProjectOrders(_context.Orders.Where(o => o.Id == orderId))
            .FirstOrDefaultAsync() ?? throw new InvalidOperationException("Order not found.");
    }

    private IQueryable<OrderDto> ProjectOrders(IQueryable<Order> query)
    {
        return query.Select(o => new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Subtotal = o.Subtotal,
                ShippingCost = o.ShippingCost,
                Tax = o.Tax,
                Total = o.Total,
                Status = o.Status.ToString(),
                Notes = o.Notes,
                CustomerName = o.User.FirstName + " " + o.User.LastName,
                CustomerEmail = o.User.Email ?? "",
                CreatedAt = o.CreatedAt,
                ShippingAddress = new AddressDto
                {
                    Id = o.ShippingAddress.Id,
                    FullName = o.ShippingAddress.FullName,
                    PhoneNumber = o.ShippingAddress.PhoneNumber,
                    StreetAddress = o.ShippingAddress.StreetAddress,
                    City = o.ShippingAddress.City,
                    State = o.ShippingAddress.State,
                    ZipCode = o.ShippingAddress.ZipCode,
                    Country = o.ShippingAddress.Country
                },
                BillingAddress = new AddressDto
                {
                    Id = o.BillingAddress.Id,
                    FullName = o.BillingAddress.FullName,
                    PhoneNumber = o.BillingAddress.PhoneNumber,
                    StreetAddress = o.BillingAddress.StreetAddress,
                    City = o.BillingAddress.City,
                    State = o.BillingAddress.State,
                    ZipCode = o.BillingAddress.ZipCode,
                    Country = o.BillingAddress.Country
                },
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    ProductImage = oi.Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList()
            });
    }
}
