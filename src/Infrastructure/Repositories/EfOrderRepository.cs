using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Domain.Entities;
using LemonadeEmporium.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LemonadeEmporium.Infrastructure.Repositories;

public class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public EfOrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Return with items loaded
        return await _context.Orders
            .Include(o => o.Items)
            .FirstAsync(o => o.Id == order.Id, cancellationToken);
    }

    public async Task<Order> UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Return with items loaded
        return await _context.Orders
            .Include(o => o.Items)
            .FirstAsync(o => o.Id == order.Id, cancellationToken);
    }

    public async Task<(IEnumerable<Order> Orders, int TotalCount)> ListAsync(
        string? customerId = null,
        decimal? minTotal = null,
        decimal? maxTotal = null,
        bool includeDeleted = false,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders.Include(o => o.Items).AsQueryable();

        // Apply filters
        if (!includeDeleted)
            query = query.Where(o => !o.IsDeleted);

        if (!string.IsNullOrEmpty(customerId))
            query = query.Where(o => o.CustomerId == customerId);

        if (minTotal.HasValue)
            query = query.Where(o => o.Total >= minTotal.Value);

        if (maxTotal.HasValue)
            query = query.Where(o => o.Total <= maxTotal.Value);

        // Get total count for pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination and ordering
        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (orders, totalCount);
    }
}
