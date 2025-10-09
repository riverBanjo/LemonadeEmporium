using Azure.Messaging.ServiceBus;
using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace LemonadeEmporium.Infrastructure.Services;

public class ServiceBusOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string QueueName { get; set; } = "order-events";
}

public class ServiceBusOrderEventsPublisher : IOrderEventsPublisher
{
    private readonly ServiceBusOptions _options;
    private readonly ILogger<ServiceBusOrderEventsPublisher> _logger;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly ServiceBusSender _sender;

    public ServiceBusOrderEventsPublisher(
        IOptions<ServiceBusOptions> options,
        ILogger<ServiceBusOrderEventsPublisher> logger)
    {
        _options = options.Value;
        _logger = logger;
        
        // Initialize Azure Service Bus client
        _serviceBusClient = new ServiceBusClient(_options.ConnectionString);
        _sender = _serviceBusClient.CreateSender(_options.QueueName);
    }

    public async Task PublishCreatedAsync(Order order, CancellationToken cancellationToken = default)
    {
        try
        {
            var orderCreatedEvent = new
            {
                EventType = "OrderCreated",
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                Total = order.Total,
                CreatedAt = order.CreatedAt,
                ItemCount = order.Items.Count,
                Items = order.Items.Select(i => new
                {
                    i.Id,
                    i.Sku,
                    i.Quantity,
                    i.Price
                })
            };

            var messageBody = JsonSerializer.Serialize(orderCreatedEvent);
            var message = new ServiceBusMessage(messageBody)
            {
                MessageId = Guid.NewGuid().ToString(),
                Subject = "OrderCreated",
                ContentType = "application/json"
            };

            await _sender.SendMessageAsync(message, cancellationToken);

            _logger.LogInformation("Order created event sent to Service Bus: OrderId={OrderId}, MessageId={MessageId}",
                order.Id, message.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish order created event to Service Bus: OrderId={OrderId}",
                order.Id);
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_sender != null)
        {
            await _sender.DisposeAsync();
        }
        
        if (_serviceBusClient != null)
        {
            await _serviceBusClient.DisposeAsync();
        }
    }
}
