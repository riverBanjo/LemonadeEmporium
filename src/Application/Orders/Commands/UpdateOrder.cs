using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Application.DTOs;
using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Orders.Commands;

public class UpdateOrderCommand
{
    public Guid OrderId { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class UpdateOrderHandler
{
    private readonly IOrderRepository _repository;

    public UpdateOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderDto?> HandleAsync(UpdateOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null)
            return null;

        var orderItems = command.Items.Select(item => new OrderItem(item.Sku, item.Quantity, item.Price));
        order.UpdateItems(orderItems);

        var updatedOrder = await _repository.UpdateAsync(order, cancellationToken);

        return MapToDto(updatedOrder);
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
