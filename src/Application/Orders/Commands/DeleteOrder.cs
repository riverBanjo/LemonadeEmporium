using LemonadeEmporium.Application.Abstractions;

namespace LemonadeEmporium.Application.Orders.Commands;

public class DeleteOrderCommand
{
    public Guid OrderId { get; set; }
}

public class DeleteOrderHandler
{
    private readonly IOrderRepository _repository;

    public DeleteOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(DeleteOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null)
            return false;

        order.SoftDelete();
        await _repository.UpdateAsync(order, cancellationToken);

        return true;
    }
}
