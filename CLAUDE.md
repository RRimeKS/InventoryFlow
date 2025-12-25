# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run Commands

```bash
# Build entire solution
dotnet build InventoryFlow.sln

# Build specific service
dotnet build src/Services/Procurement/InventoryFlow.Procurement.Api.csproj

# Run a specific service (from repo root)
dotnet run --project src/Services/Auth/InventoryFlow.Auth.Api.csproj
dotnet run --project src/Services/Procurement/InventoryFlow.Procurement.Api.csproj
dotnet run --project src/Services/Inventory/InventoryFlow.Inventory.Api.csproj
dotnet run --project src/Services/Sales/InventoryFlow.Sales.Api.csproj
dotnet run --project src/Gateways/InventoryFlow.Gateway/InventoryFlow.Gateway.csproj

# Start infrastructure (MySQL, RabbitMQ, phpMyAdmin)
docker-compose up -d
```

## Architecture Overview

InventoryFlow is a microservices-based inventory management system using .NET 9 (Gateway uses .NET 10).

### Services

- **Auth Service** (port 7100): JWT-based authentication. Register/Login endpoints with role-based authorization (Admin/User).
- **Procurement Service** (port 7034): Manages suppliers, products, and inbound orders. Publishes `IStockArrivedEvent` when goods are received.
- **Inventory Service** (port 7198): Maintains stock levels using FIFO lot tracking. Consumes `IStockArrivedEvent` to add stock and `IOrderCreatedEvent` to deduct stock.
- **Sales Service** (port 7029): Handles sales orders. Publishes `IOrderCreatedEvent` when sales are made.
- **Gateway** (YARP reverse proxy): JWT validation middleware. Routes `/api/auth/*` to Auth; `/api/supplier/*`, `/api/orders/*`, `/api/product/*` to Procurement; `/api/sales/*` to Sales; `/api/inventory/*` to Inventory.

### Communication Patterns

- **Sync**: REST APIs via Gateway (YARP)
- **Async**: RabbitMQ via MassTransit for inter-service events
  - `stock-arrived-queue`: Procurement -> Inventory (stock receipt)
  - `stock-sales-queue`: Sales -> Inventory (stock deduction)

### Code Organization (per service)

Services follow Vertical Slice Architecture with CQRS:
- `Features/{Domain}/Commands/` - MediatR command handlers
- `Features/{Domain}/Queries/` - MediatR query handlers
- `Controllers/` - Thin controllers delegating to MediatR
- `Entities/` - EF Core domain models
- `Data/` - DbContext
- `Repositories/` - Generic repository pattern (Procurement only)

### Shared Project

`InventoryFlow.Shared` contains:
- Event interfaces (`IStockArrivedEvent`, `IOrderCreatedEvent`) for MassTransit contracts
- Shared DTOs (`StockItemDto`, `OrderItemDto`)

### Infrastructure

- **Database**: MySQL 8.0 (separate database per service: `inventory_auth`, `inventory_flow`, `inventory_stock`, `inventory_sales`)
- **Message Broker**: RabbitMQ 3 with management UI on port 15672
- **DB Admin**: phpMyAdmin on port 8080

### Key Patterns

- JWT authentication with role-based authorization (Gateway validates tokens)
- Generic Repository (`IRepository<T>`) in Procurement and Auth services
- MediatR for command/query handling (Procurement, Sales, Auth)
- MassTransit consumers implement `IConsumer<TEvent>`
- FIFO inventory tracking via `InventoryLot.CreatedDate` ordering
- BCrypt password hashing in Auth service
