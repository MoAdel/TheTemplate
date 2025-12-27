# TheTemplate - DDD Clean Architecture .NET Template

A comprehensive .NET template solution following **Domain-Driven Design (DDD)** and **Clean Architecture** principles. This template provides a solid foundation for building scalable, maintainable, and testable applications using the latest .NET technologies with optional CQRS, caching, messaging, background jobs, and comprehensive monitoring.

## Architecture Overview

This solution follows Clean Architecture with clear separation of concerns across multiple layers:

```
┌─────────────────────────────────────┐
│   Presentation Layer                │
│   (API, Blazor Server, WASM, Hybrid)│
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   Application Layer                 │
│   (Services, CQRS, DTOs, Validators) │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   Domain Layer                      │
│   (Entities, Value Objects, Events)│
│   (Specifications)                 │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   Infrastructure Layer              │
│   (EF Core, Identity, Cache,       │
│    Messaging, Background Jobs,      │
│    Monitoring)                      │
└─────────────────────────────────────┘
```

## Solution Structure

```
TheTemplate/
├── src/
│   ├── Domain/                          # Core business logic (innermost layer)
│   │   ├── Common/                      # BaseEntity, AggregateRoot, ValueObject
│   │   ├── Entities/                    # Domain entities
│   │   ├── ValueObjects/                # Value objects
│   │   ├── Events/                      # Domain events
│   │   ├── Interfaces/                  # Repository interfaces
│   │   ├── Exceptions/                  # Domain exceptions
│   │   ├── Enums/                       # Domain enumerations
│   │   └── Specifications/              # Specification pattern
│   │
│   ├── Application/                     # Use cases and orchestration
│   │   ├── Commands/                    # CQRS Commands (optional)
│   │   ├── Queries/                     # CQRS Queries (optional)
│   │   ├── Handlers/                    # CQRS Handlers (optional)
│   │   ├── Behaviors/                   # MediatR behaviors
│   │   ├── Services/                    # Application services (traditional)
│   │   ├── Interfaces/                  # Service interfaces
│   │   ├── DTOs/                        # Data Transfer Objects
│   │   ├── Mappings/                    # Object mapping
│   │   ├── Validators/                  # FluentValidation
│   │   └── Extensions/                  # Service registration
│   │
│   ├── Infrastructure/                   # External concerns
│   │   ├── Persistence/                  # EF Core, repositories
│   │   ├── Identity/                    # ASP.NET Core Identity
│   │   ├── Caching/                      # Redis/Memory cache
│   │   ├── Messaging/                    # Event bus, message queue
│   │   ├── BackgroundJobs/              # Hangfire
│   │   ├── Monitoring/                   # OpenTelemetry
│   │   ├── Services/                    # External services
│   │   └── Extensions/                  # Service registration
│   │
│   ├── Presentation/
│   │   ├── Api/                          # REST API
│   │   │   ├── Controllers/              # API controllers
│   │   │   ├── Middleware/               # Custom middleware
│   │   │   ├── Filters/                  # Action filters
│   │   │   └── Extensions/               # API configuration
│   │   ├── Blazor.Server/                # Blazor Server
│   │   ├── Blazor.WebAssembly/            # Blazor WASM
│   │   └── Blazor.Hybrid/                 # Blazor Hybrid
│   │
│   └── Shared/                            # Shared contracts
│
└── tests/                                 # Test projects (structure ready)
    ├── Domain.Tests/                     # Domain unit tests
    ├── Application.Tests/                # Application unit tests
    ├── Infrastructure.Tests/              # Infrastructure integration tests
    ├── Api.Tests/                         # API integration tests
    └── E2E.Tests/                         # End-to-end tests
```

## Technology Stack

### Core Framework
- **.NET 10.0** - Latest .NET framework
- **C# 14** - Latest C# language features

### Data Access
- **Entity Framework Core 10.0** - ORM with SQL Server
- **Specification Pattern** - Complex query encapsulation

### Application Patterns
- **MediatR 12+** - CQRS implementation (optional)
- **FluentValidation** - Input validation
- **AutoMapper** - Object-to-object mapping

### Infrastructure
- **ASP.NET Core Identity** - User management and authentication
- **JWT Bearer** - Token-based authentication
- **Redis** - Distributed caching (optional)
- **RabbitMQ** - Message broker (optional)
- **Hangfire** - Background job processing (optional)

### API Features
- **API Versioning** - URL and header-based versioning
- **Rate Limiting** - Token bucket algorithm
- **Health Checks** - Database, cache, and service health
- **OpenTelemetry** - Distributed tracing, metrics, and observability

### Frontend
- **Blazor Server** - Server-side Blazor with SignalR
- **Blazor WebAssembly** - Client-side Blazor SPA
- **Blazor Hybrid** - Cross-platform mobile/desktop support

### Logging & Monitoring
- **Serilog** - Structured logging
- **OpenTelemetry** - Observability
- **Swagger/OpenAPI** - API documentation

## Key Features

### Domain Layer
- **BaseEntity**: Common properties for all entities (Id, CreatedAt, UpdatedAt, etc.)
- **AggregateRoot**: Base class for aggregate roots with domain event support
- **ValueObject**: Base class for value objects with value equality
- **Domain Events**: Support for domain events
- **Repository Pattern**: Generic repository interface
- **Specification Pattern**: Encapsulate complex business rules and queries

### Application Layer
- **Application Services**: Orchestrate use cases (traditional pattern)
- **CQRS (Optional)**: Commands, Queries, and Handlers with MediatR
- **Pipeline Behaviors**: Validation, Logging, and Transaction behaviors
- **DTOs**: Immutable data transfer objects
- **FluentValidation**: Input validation
- **Mapping Extensions**: Object mapping

### Infrastructure Layer
- **Entity Framework Core**: DbContext and repository implementations
- **Unit of Work**: Transaction management
- **ASP.NET Core Identity**: User authentication and authorization
- **JWT Authentication**: Token-based authentication
- **Caching**: Redis and in-memory cache support
- **Messaging**: RabbitMQ event bus with Outbox pattern
- **Background Jobs**: Hangfire for scheduled and recurring tasks
- **Monitoring**: OpenTelemetry for distributed tracing and metrics
- **Serilog**: Structured logging

### Presentation Layer
- **REST API**: RESTful endpoints with Swagger documentation
- **API Versioning**: URL and header-based versioning support
- **Rate Limiting**: Per-endpoint and per-user rate limits
- **Health Checks**: Database, cache, and service health monitoring
- **Error Handling**: Global exception handling middleware
- **Blazor Server**: Server-side Blazor with SignalR
- **Blazor WebAssembly**: Client-side Blazor SPA
- **Blazor Hybrid**: Cross-platform mobile/desktop support

## Feature Flags

All optional features can be enabled/disabled via configuration:

```json
{
  "Features": {
    "UseCQRS": false,
    "UseCaching": true,
    "UseMessaging": false,
    "UseBackgroundJobs": false,
    "UseMonitoring": false
  }
}
```

## Getting Started

### Prerequisites

- .NET 10.0 SDK or later
- SQL Server (LocalDB is fine for development)
- (Optional) Redis for distributed caching
- (Optional) RabbitMQ for messaging
- Visual Studio 2022 or VS Code

### Setup Instructions

1. **Clone or use this template**
   ```bash
   git clone <repository-url>
   cd TheTemplate
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection strings**
   - Edit `src/Presentation/Api/appsettings.json`
   - Update the `DefaultConnection` connection string to point to your SQL Server instance

4. **Configure feature flags**
   - Edit `src/Presentation/Api/appsettings.json`
   - Enable/disable features in the `Features` section

5. **Run database migrations**
   ```bash
   cd src/Infrastructure
   dotnet ef migrations add InitialCreate --startup-project ../Presentation/Api
   dotnet ef database update --startup-project ../Presentation/Api
   ```

6. **Update JWT Secret Key**
   - Edit `src/Presentation/Api/appsettings.json`
   - Change the `JwtSettings:SecretKey` to a secure random string (at least 32 characters)

7. **Run the API**
   ```bash
   cd src/Presentation/Api
   dotnet run
   ```

8. **Access Swagger UI**
   - Navigate to `https://localhost:7000/swagger`

9. **Access Health Checks**
   - `/health` - Overall health status
   - `/health/ready` - Readiness probe
   - `/health/live` - Liveness probe

10. **Access Hangfire Dashboard** (if enabled)
    - Navigate to `https://localhost:7000/hangfire`

## API Endpoints

### Authentication
- `POST /api/v1/auth/register` - Register a new user
- `POST /api/v1/auth/login` - Login and get JWT token

### Users
- `GET /api/v1/users` - Get all users (requires authentication)
- `GET /api/v1/users/{id}` - Get user by ID (requires authentication)
- `POST /api/v1/users` - Create a new user (requires authentication)
- `PUT /api/v1/users/{id}` - Update a user (requires authentication)
- `DELETE /api/v1/users/{id}` - Delete a user (requires authentication)
- `POST /api/v1/users/{id}/activate` - Activate a user (requires authentication)
- `POST /api/v1/users/{id}/deactivate` - Deactivate a user (requires authentication)

**Note**: API versioning supports URL-based (`/api/v1/...`) and header-based (`X-API-Version: 1.0`) versioning.

## Architecture Patterns

### Domain-Driven Design (DDD)
- **Aggregates**: Entities grouped by aggregate roots
- **Value Objects**: Immutable objects without identity
- **Domain Events**: Events that represent business occurrences
- **Repository Pattern**: Abstraction over data access
- **Specification Pattern**: Encapsulate complex business rules

### Clean Architecture
- **Dependency Rule**: Inner layers don't depend on outer layers
- **Separation of Concerns**: Clear boundaries between layers
- **Dependency Inversion**: Interfaces define contracts

### CQRS (Optional)
- **Commands**: Write operations that modify state
- **Queries**: Read operations that retrieve data
- **Handlers**: Process commands and queries
- **Behaviors**: Cross-cutting concerns (validation, logging, transactions)

### Other Patterns
- **Repository Pattern**: Data access abstraction
- **Unit of Work**: Transaction management
- **Service Pattern**: Application service orchestration
- **DTO Pattern**: Data transfer objects
- **Outbox Pattern**: Reliable event publishing
- **Specification Pattern**: Complex query encapsulation

## Configuration

### Feature Flags
```json
{
  "Features": {
    "UseCQRS": false,
    "UseCaching": true,
    "UseMessaging": false,
    "UseBackgroundJobs": false,
    "UseMonitoring": false
  }
}
```

### Caching
```json
{
  "Cache": {
    "Provider": "Memory",
    "Redis": {
      "ConnectionString": "localhost:6379",
      "InstanceName": "TheTemplate"
    },
    "DefaultTtl": 3600
  }
}
```

### Messaging
```json
{
  "Messaging": {
    "Provider": "RabbitMQ",
    "ExchangeName": "thetemplate.events",
    "RabbitMQ": {
      "ConnectionString": "amqp://guest:guest@localhost:5672/"
    }
  }
}
```

### Background Jobs
```json
{
  "Hangfire": {
    "DashboardPath": "/hangfire",
    "WorkerCount": 5,
    "AllowedRoles": []
  }
}
```

### Rate Limiting
```json
{
  "RateLimiting": {
    "Enabled": true,
    "DefaultLimit": 100,
    "DefaultWindowSeconds": 60,
    "EndpointLimits": [
      {
        "Path": "/api/v1/auth",
        "Limit": 10,
        "WindowSeconds": 60
      }
    ]
  }
}
```

### OpenTelemetry
```json
{
  "OpenTelemetry": {
    "ServiceName": "TheTemplate",
    "ServiceVersion": "1.0.0",
    "Otlp": {
      "Endpoint": "http://localhost:4317"
    }
  }
}
```

### Connection Strings
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TheTemplateDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### JWT Settings
```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "TheTemplate",
    "Audience": "TheTemplate"
  }
}
```

## Development Guidelines

### Adding a New Entity

1. Create entity in `Domain/Entities/`
2. Create EF Core configuration in `Infrastructure/Persistence/Configurations/`
3. Add DbSet to `ApplicationDbContext`
4. Create repository interface in `Domain/Interfaces/` (if needed)
5. Create repository implementation in `Infrastructure/Persistence/Repositories/`
6. Create DTOs in `Application/DTOs/`
7. Create validators in `Application/Validators/`
8. Create service interface in `Application/Interfaces/`
9. Create service implementation in `Application/Services/` (or CQRS Commands/Queries)
10. Create controller in `Presentation/Api/Controllers/`

### Using CQRS

When `Features:UseCQRS` is enabled:

1. Create Commands in `Application/Commands/`
2. Create Queries in `Application/Queries/`
3. Create Handlers in `Application/Handlers/`
4. Use `IMediator` in controllers instead of services

### Using Specifications

```csharp
var spec = new UserSpecifications.ActiveUsers();
var activeUsers = await _userRepository.FindAsync(spec, cancellationToken);
```

### Adding Background Jobs

1. Create job class in `Infrastructure/BackgroundJobs/Jobs/`
2. Register in `HangfireExtensions.cs` or use `RecurringJob.AddOrUpdate`

### Publishing Domain Events

```csharp
// In your aggregate root
AddDomainEvent(new UserCreatedEvent(userId, email));

// Events are automatically published via Outbox pattern
```

## Best Practices

1. **SOLID Principles**: Applied throughout all layers
2. **DRY**: Shared code in appropriate layers
3. **Immutability**: Value objects and DTOs are immutable
4. **Async/Await**: All I/O operations are asynchronous
5. **Error Handling**: Consistent error handling strategy with global middleware
6. **Logging**: Structured logging with Serilog and OpenTelemetry
7. **Security**: Input validation, SQL injection prevention, rate limiting
8. **Performance**: Efficient queries, async operations, caching
9. **Observability**: Distributed tracing, metrics, and health checks

## Project Dependencies

### Domain Layer
- No dependencies (pure business logic)

### Application Layer
- Domain (references Domain)
- AutoMapper.Extensions.Microsoft.DependencyInjection
- FluentValidation.AspNetCore
- MediatR (for CQRS)

### Infrastructure Layer
- Application (references Application)
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.AspNetCore.Authentication.JwtBearer
- Serilog.AspNetCore
- StackExchange.Redis (for caching)
- RabbitMQ.Client (for messaging)
- Hangfire.Core, Hangfire.AspNetCore, Hangfire.SqlServer (for background jobs)
- OpenTelemetry.* (for monitoring)

### Presentation Layer
- Application (references Application)
- Infrastructure (references Infrastructure, for API and Blazor Server)
- Asp.Versioning.Mvc (for API versioning)
- Various Blazor packages

## Testing

Test project structure is ready for implementation:
- **Domain.Tests**: Unit tests for entities, value objects, and specifications
- **Application.Tests**: Unit tests for services and CQRS handlers
- **Infrastructure.Tests**: Integration tests with Testcontainers
- **Api.Tests**: API integration tests with WebApplicationFactory
- **E2E.Tests**: End-to-end tests with Playwright

## Contributing

This is a template project. Feel free to use it as a starting point for your own projects.

## License

This template is provided as-is for educational and commercial use.

## Support

For issues and questions, please refer to the documentation or create an issue in the repository.
