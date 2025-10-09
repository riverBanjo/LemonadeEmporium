using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Application.DTOs;
using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Orders.Commands;

public class CreateOrderCommand
{
    public string CustomerId { get; set; } = string.Empty;
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class CreateOrderHandler
{
    private readonly IOrderRepository _repository;
    private readonly IOrderEventsPublisher _eventsPublisher;

    public CreateOrderHandler(IOrderRepository repository, IOrderEventsPublisher eventsPublisher)
    {
        _repository = repository;
        _eventsPublisher = eventsPublisher;
    }

    public async Task<OrderDto> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
    {
        var orderItems = command.Items.Select(item => new OrderItem(item.Sku, item.Quantity, item.Price));
        var order = new Order(command.CustomerId, orderItems);

        var createdOrder = await _repository.AddAsync(order, cancellationToken);
        
        await _eventsPublisher.PublishCreatedAsync(createdOrder, cancellationToken);

        return MapToDto(createdOrder);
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
