using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace LemonadeEmporium.Infrastructure.Services;

public class InMemoryOrderEventsPublisher : IOrderEventsPublisher
{
    private readonly ILogger<InMemoryOrderEventsPublisher> _logger;

    public InMemoryOrderEventsPublisher(ILogger<InMemoryOrderEventsPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishCreatedAsync(Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Order created event published: OrderId={OrderId}, CustomerId={CustomerId}, Total={Total:C}, ItemCount={ItemCount}",
            order.Id, order.CustomerId, order.Total, order.Items.Count);

        // Simulate async work
        return Task.CompletedTask;
    }
}
