using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Application.DTOs;
using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Orders.Queries;

public class GetOrderQuery
{
    public Guid OrderId { get; set; }
}

public class GetOrderHandler
{
    private readonly IOrderRepository _repository;

    public GetOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderDto?> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(query.OrderId, cancellationToken);
        return order == null ? null : MapToDto(order);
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
