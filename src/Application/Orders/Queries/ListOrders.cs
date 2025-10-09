using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Application.DTOs;
using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Orders.Queries;

public class ListOrdersQuery
{
    public string? CustomerId { get; set; }
    public decimal? MinTotal { get; set; }
    public decimal? MaxTotal { get; set; }
    public bool IncludeDeleted { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class ListOrdersHandler
{
    private readonly IOrderRepository _repository;

    public ListOrdersHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<OrderDto>> HandleAsync(ListOrdersQuery query, CancellationToken cancellationToken = default)
    {
        var (orders, totalCount) = await _repository.ListAsync(
            query.CustomerId,
            query.MinTotal,
            query.MaxTotal,
            query.IncludeDeleted,
            query.Page,
            query.PageSize,
            cancellationToken);

        return new PagedResult<OrderDto>
        {
            Items = orders.Select(MapToDto),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            IsLocked = order.IsLocked,
            IsDeleted = order.IsDeleted,
            Items = order.Items.Select(item => new OrderItemDto
            {
                Id = item.Id,
                Sku = item.Sku,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList()
        };
    }
}
