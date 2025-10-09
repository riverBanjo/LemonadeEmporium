using LemonadeEmporium.Domain.Entities;

namespace LemonadeEmporium.Application.Abstractions;

public interface IOrderEventsPublisher
{
    Task PublishCreatedAsync(Order order, CancellationToken cancellationToken = default);
}
