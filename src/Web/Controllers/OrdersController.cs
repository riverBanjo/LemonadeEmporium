using FluentValidation;
using LemonadeEmporium.Application.DTOs;
using LemonadeEmporium.Application.Orders.Commands;
using LemonadeEmporium.Application.Orders.Queries;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LemonadeEmporium.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[SwaggerTag("Orders management - CRUD operations with business rules")]
public class OrdersController : ControllerBase
{
    private readonly CreateOrderHandler _createOrderHandler;
    private readonly UpdateOrderHandler _updateOrderHandler;
    private readonly DeleteOrderHandler _deleteOrderHandler;
    private readonly LockOrderHandler _lockOrderHandler;
    private readonly GetOrderHandler _getOrderHandler;
    private readonly ListOrdersHandler _listOrdersHandler;
    private readonly IValidator<CreateOrderCommand> _createOrderValidator;
    private readonly IValidator<UpdateOrderCommand> _updateOrderValidator;
    private readonly IValidator<ListOrdersQuery> _listOrdersValidator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        CreateOrderHandler createOrderHandler,
        UpdateOrderHandler updateOrderHandler,
        DeleteOrderHandler deleteOrderHandler,
        LockOrderHandler lockOrderHandler,
        GetOrderHandler getOrderHandler,
        ListOrdersHandler listOrdersHandler,
        IValidator<CreateOrderCommand> createOrderValidator,
        IValidator<UpdateOrderCommand> updateOrderValidator,
        IValidator<ListOrdersQuery> listOrdersValidator,
        ILogger<OrdersController> logger)
    {
        _createOrderHandler = createOrderHandler;
        _updateOrderHandler = updateOrderHandler;
        _deleteOrderHandler = deleteOrderHandler;
        _lockOrderHandler = lockOrderHandler;
        _getOrderHandler = getOrderHandler;
        _listOrdersHandler = listOrdersHandler;
        _createOrderValidator = createOrderValidator;
        _updateOrderValidator = updateOrderValidator;
        _listOrdersValidator = listOrdersValidator;
        _logger = logger;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create a new order", Description = "Creates a new order with the specified items and calculates the total")]
    [SwaggerResponse(201, "Order created successfully", typeof(OrderDto))]
    [SwaggerResponse(400, "Invalid request data")]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand
        {
            CustomerId = request.CustomerId,
            Items = request.Items
        };

        var validationResult = await _createOrderValidator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return BadRequest(ModelState);
        }

        try
        {
            var order = await _createOrderHandler.HandleAsync(command, cancellationToken);
            _logger.LogInformation("Order created: {OrderId}", order.Id);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid order creation attempt: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Get order by ID", Description = "Retrieves a specific order by its ID")]
    [SwaggerResponse(200, "Order found", typeof(OrderDto))]
    [SwaggerResponse(404, "Order not found")]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOrderQuery { OrderId = id };
        var order = await _getOrderHandler.HandleAsync(query, cancellationToken);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpGet]
    [SwaggerOperation(Summary = "List orders with filtering and pagination", Description = "Gets a paginated list of orders with optional filtering by customer ID, total amount range")]
    [SwaggerResponse(200, "Orders retrieved successfully", typeof(PagedResult<OrderDto>))]
    [SwaggerResponse(400, "Invalid query parameters")]
    public async Task<ActionResult<PagedResult<OrderDto>>> ListOrders(
        [FromQuery] string? customerId = null,
        [FromQuery] decimal? minTotal = null,
        [FromQuery] decimal? maxTotal = null,
        [FromQuery] bool includeDeleted = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListOrdersQuery
        {
            CustomerId = customerId,
            MinTotal = minTotal,
            MaxTotal = maxTotal,
            IncludeDeleted = includeDeleted,
            Page = page,
            PageSize = pageSize
        };

        var validationResult = await _listOrdersValidator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return BadRequest(ModelState);
        }

        var result = await _listOrdersHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Update order items", Description = "Updates the items of an existing order. Cannot update locked orders.")]
    [SwaggerResponse(200, "Order updated successfully", typeof(OrderDto))]
    [SwaggerResponse(400, "Invalid request data")]
    [SwaggerResponse(404, "Order not found")]
    [SwaggerResponse(409, "Order is locked and cannot be updated")]
    public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id, [FromBody] UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateOrderCommand
        {
            OrderId = id,
            Items = request.Items
        };

        var validationResult = await _updateOrderValidator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return BadRequest(ModelState);
        }

        try
        {
            var order = await _updateOrderHandler.HandleAsync(command, cancellationToken);
            if (order == null)
            {
                return NotFound();
            }

            _logger.LogInformation("Order updated: {OrderId}", order.Id);
            return Ok(order);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("locked"))
        {
            _logger.LogWarning("Attempt to update locked order: {OrderId}", id);
            return Conflict(new { message = ex.Message, orderId = id });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid order update attempt: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Delete order (soft delete)", Description = "Soft deletes an order by marking it as deleted")]
    [SwaggerResponse(204, "Order deleted successfully")]
    [SwaggerResponse(404, "Order not found")]
    public async Task<ActionResult> DeleteOrder(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteOrderCommand { OrderId = id };
        var success = await _deleteOrderHandler.HandleAsync(command, cancellationToken);

        if (!success)
        {
            return NotFound();
        }

        _logger.LogInformation("Order soft deleted: {OrderId}", id);
        return NoContent();
    }

    [HttpPost("{id:guid}/lock")]
    [SwaggerOperation(Summary = "Lock order", Description = "Locks an order to prevent further modifications")]
    [SwaggerResponse(204, "Order locked successfully")]
    [SwaggerResponse(404, "Order not found")]
    public async Task<ActionResult> LockOrder(Guid id, CancellationToken cancellationToken)
    {
        var command = new LockOrderCommand { OrderId = id };
        var success = await _lockOrderHandler.HandleAsync(command, cancellationToken);

        if (!success)
        {
            return NotFound();
        }

        _logger.LogInformation("Order locked: {OrderId}", id);
        return NoContent();
    }
}
