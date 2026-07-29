using Microsoft.EntityFrameworkCore;
using SoundStore.API.Data;
using SoundStore.API.Interfaces;

namespace SoundStore.API.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> CreateOrderAsync(string userId, CreateOrderDto dto)
    {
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

        var subtotal = cartItems.Sum(c => c.Product.Price * c.Quantity);
        var shipping = subtotal > 100 ? 0 : 9.99m;
        var tax = Math.Round(subtotal * 0.08m, 2);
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

        foreach (var cartItem in cartItems)
        {
            cartItem.Product.StockQuantity -= cartItem.Quantity;
        }

        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();

        return await MapOrderToDto(order);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(string userId, int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.Images)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        return order == null ? null : await MapOrderToDto(order);
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(string userId)
    {
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.Images)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var result = new List<OrderDto>();
        foreach (var order in orders)
            result.Add(await MapOrderToDto(order));

        return result;
    }

    public async Task<OrderDto> CancelOrderAsync(string userId, int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (order.Status != Models.OrderStatus.Pending && order.Status != Models.OrderStatus.Processing)
            throw new ArgumentException("Only pending or processing orders can be cancelled.");

        order.Status = Models.OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        foreach (var item in order.OrderItems)
            item.Product.StockQuantity += item.Quantity;

        await _context.SaveChangesAsync();

        return await MapOrderToDto(order);
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.BillingAddress)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.Images)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var result = new List<OrderDto>();
        foreach (var order in orders)
            result.Add(await MapOrderToDto(order));

        return result;
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, string status)
    {
        var order = await _context.Orders.FindAsync(orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        if (!Enum.TryParse<Models.OrderStatus>(status, true, out var orderStatus))
            throw new ArgumentException("Invalid order status.");

        order.Status = orderStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await MapOrderToDto(order);
    }

    private async Task<OrderDto> MapOrderToDto(Models.Order order)
    {
        if (order.User == null)
            order.User = (await _context.Users.FindAsync(order.UserId))!;

        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Subtotal = order.Subtotal,
            ShippingCost = order.ShippingCost,
            Tax = order.Tax,
            Total = order.Total,
            Status = order.Status.ToString(),
            Notes = order.Notes,
            CustomerName = $"{order.User.FirstName} {order.User.LastName}",
            CustomerEmail = order.User.Email ?? "",
            CreatedAt = order.CreatedAt,
            ShippingAddress = new AddressDto
            {
                Id = order.ShippingAddress!.Id,
                FullName = order.ShippingAddress.FullName,
                PhoneNumber = order.ShippingAddress.PhoneNumber,
                StreetAddress = order.ShippingAddress.StreetAddress,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                ZipCode = order.ShippingAddress.ZipCode,
                Country = order.ShippingAddress.Country
            },
            BillingAddress = new AddressDto
            {
                Id = order.BillingAddress!.Id,
                FullName = order.BillingAddress.FullName,
                PhoneNumber = order.BillingAddress.PhoneNumber,
                StreetAddress = order.BillingAddress.StreetAddress,
                City = order.BillingAddress.City,
                State = order.BillingAddress.State,
                ZipCode = order.BillingAddress.ZipCode,
                Country = order.BillingAddress.Country
            },
            Items = order.OrderItems?.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "",
                ProductImage = oi.Product?.Images?.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault() ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice
            }).ToList() ?? new()
        };
    }
}
