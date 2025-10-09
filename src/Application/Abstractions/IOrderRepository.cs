using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default);
    Task<Order> UpdateAsync(Order order, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Order> Orders, int TotalCount)> ListAsync(
        string? customerId = null,
        decimal? minTotal = null,
        decimal? maxTotal = null,
        bool includeDeleted = false,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
