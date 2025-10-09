using LemonadeEmporium.Application.Abstractions;

namespace LemonadeEmporium.Application.Orders.Commands;

public class LockOrderCommand
{
    public Guid OrderId { get; set; }
}

public class LockOrderHandler
{
    private readonly IOrderRepository _repository;

    public LockOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(LockOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null)
            return false;

        order.Lock();
        await _repository.UpdateAsync(order, cancellationToken);

        return true;
    }
}
