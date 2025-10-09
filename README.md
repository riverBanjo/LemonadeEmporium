# LemonadeEmporium Orders API

## Quick Start

### Prerequisites
- .NET 8 SDK
- Your favorite IDE (Visual Studio, VS Code, Rider)

### Running the Application

1. **Clone and navigate to the project**:
   ```bash
   cd LemonadeEmporium
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

4. **Access the API**:
   - API Base URL: `https://localhost:7081` or `http://localhost:5081`
   - Swagger UI: `https://localhost:7081/swagger`

### Configuration

The application uses `appsettings.json` for configuration:

```json
{
  "UseInMemoryDatabase": true,          // Use InMemory DB for development
  "UseServiceBusEvents": false,         // Use InMemory event publisher
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=lemonade.db"  // SQLite connection
  },
  "ServiceBus": {
    "ConnectionString": "...",           // Azure Service Bus connection
    "QueueName": "order-events"
  }
}
```

### Example Usage

#### Create an Order
```http
POST /api/orders
Content-Type: application/json

{
  "customerId": "customer-123",
  "items": [
    {
      "sku": "LEMON-001",
      "quantity": 2,
      "price": 15.50
    },
    {
      "sku": "SUGAR-001", 
      "quantity": 1,
      "price": 5.00
    }
  ]
}
```

#### Response
```json
{
  "id": "12345678-1234-1234-1234-123456789012",
  "customerId": "customer-123",
  "total": 36.00,
  "createdAt": "2024-01-01T12:00:00Z",
  "isLocked": false,
  "isDeleted": false,
  "items": [
    {
      "id": "87654321-4321-4321-4321-210987654321",
      "sku": "LEMON-001",
      "quantity": 2,
      "price": 15.50
    },
    {
      "id": "11111111-2222-3333-4444-555555555555", 
      "sku": "SUGAR-001",
      "quantity": 1,
      "price": 5.00
    }
  ]
}
```

## Architecture Overview

### Domain Layer (`src/Domain/`)
- **Entities**: `Order`, `OrderItem` with business logic

### Application Layer (`src/Application/`)
- **Commands**: `CreateOrder`, `UpdateOrder`, `DeleteOrder`, `LockOrder`  
- **Queries**: `GetOrder`, `ListOrders`
- **DTOs**: Request/response models
- **Validation**: FluentValidation rules
- **Abstractions**: Repository and event publisher interfaces

### Infrastructure Layer (`src/Infrastructure/`)
- **Persistence**: Entity Framework Core with `AppDbContext`
- **Repositories**: `EfOrderRepository` implementation
- **Services**: `InMemoryOrderEventsPublisher`, `ServiceBusOrderEventsPublisher`
- **Configuration**: Dependency injection setup

### Web Layer (`src/Web/`)
- **API Controllers**: `OrdersController` with all endpoints
- **Configuration**: Service registration in `Program.cs`

## Key Business Rules

1. **Order Creation**: 
   - Must have valid customer ID
   - Must contain at least one item
   - Items must have positive quantity and non-negative price
   - Total is automatically calculated

2. **Order Updates**:
   - Cannot update locked orders (returns 409 Conflict)
   - Must provide at least one item
   - Total is recalculated on update

3. **Order Deletion**:
   - Soft delete only (sets IsDeleted flag)
   - Deleted orders excluded from default list queries

4. **Order Locking**:
   - Once locked, orders cannot be updated
   - Lock operation is irreversible

## Event Publishing

The application supports pluggable event publishing:

- **InMemory** (Development): Logs events to console
- **Azure Service Bus** (Production): Publishes to configured queue

Events are published when orders are created, containing order details for downstream processing.

## Database Support

- **InMemory Database** (Default): Perfect for development and testing

## Testing

The application includes comprehensive test coverage:

- **Domain Tests**: Business logic validation
- **Unit Tests**: Individual component testing  
- **Integration Tests**: End-to-end API testing

```bash
dotnet test
```