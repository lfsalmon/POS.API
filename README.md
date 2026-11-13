# Restaurant POS — Backend API

An **ASP.NET Core 9 Web API** powering a restaurant Point of Sale (POS) platform. The backend is organized as a layered .NET solution and provides authentication, authorization, catalog management, sales workflows, restaurant tables, auditing, and cash-closure operations.

> Portfolio project · Backend application

## Overview

The API separates HTTP concerns, domain models, data access, and business services into dedicated projects. It uses Entity Framework Core with SQL Server for persistence and exposes REST endpoints consumed by the web and mobile clients.

## Architecture

```mermaid
flowchart TB
    CLIENTS[Angular Web / .NET MAUI Client] --> API[POS.API]
    API --> DOMAIN[POS.Domain]
    API --> SERVICES[POS.Services]
    SERVICES --> REPOS[POS.Repositories]
    REPOS --> DATA[POS.Data]
    DATA --> DB[(SQL Server)]
    API <--> HUB[SignalR Hub]
```

## Solution structure

| Project | Responsibility |
|---|---|
| `POS.API` | HTTP endpoints, dependency injection, authentication, authorization, and API configuration |
| `POS.Domain` | Domain entities, DTOs, enums, and shared result models |
| `POS.Services` | Business logic and application services |
| `POS.Repositories` | Generic and feature-specific data access |
| `POS.Data` | EF Core DbContext, SQL Server configuration, and migrations |

## Key capabilities

- **Authentication:** JWT Bearer-based authentication.
- **Authorization:** role and permission-oriented access control.
- **Restaurant catalog:** product and category management.
- **Sales operations:** sales and sale-detail workflows.
- **Table management:** restaurant table administration.
- **Cash management:** cash-closure creation, history, and details.
- **Auditing:** audit-log endpoints and persistence.
- **Real-time communication:** SignalR hub integration for application events.
- **Persistence:** Entity Framework Core with SQL Server.
- **Operational logging:** Serilog console and rolling-file sinks.
- **API exploration:** Swagger/OpenAPI integration.

## Technology stack

| Area | Technologies |
|---|---|
| Runtime and API | .NET 9, ASP.NET Core 9 |
| Data access | Entity Framework Core, SQL Server |
| Authentication | JWT Bearer |
| Mapping | AutoMapper |
| Real-time | SignalR |
| Logging | Serilog |
| API documentation | Swagger / Swashbuckle |
| Containerization | Docker |

## Main API areas

| Area | Example route |
|---|---|
| Authentication | `POST /api/Auth/login` |
| Users | `/api/Users` |
| Roles and permissions | `/api/Roles`, `/api/Permissions` |
| Categories and products | `/api/Categories`, `/api/Products` |
| Restaurant tables | `/api/Tables` |
| Sales | `/api/Sales`, `/api/SaleDetails` |
| POS sales workspace | `/api/SalesPage` |
| Cash closures | `/api/CashClosure` |
| Audit logs | `/api/AuditLogs` |
| Settings | `/api/Settings` |

## Data consistency

The EF Core model includes relational constraints and indexes for core restaurant workflows. The sales model uses SQL Server row-version concurrency support, and a filtered unique index helps enforce the rule that a table can have only one pending sale at a time.

## Getting started

### Prerequisites

- .NET 9 SDK
- SQL Server instance
- A configured connection string for the local environment

### Run the API

From the solution directory:

```bash
dotnet restore
dotnet build
dotnet run --project Application/POS.API/POS.API
```

Use the launch profile configured in the project to access the API and its Swagger UI.

### Docker

A multi-stage Dockerfile is included to build and publish the API using the .NET 9 SDK and ASP.NET runtime images.

## Related components

- **POS** — Angular web application.
- **POS.Mobile** — .NET MAUI client for restaurant staff.
- **POSInstaller** — WPF installer and deployment tooling.

## Security note

Configure credentials, JWT signing keys, and connection strings through local environment-specific configuration or a secrets manager. Do not commit production secrets or publish sample credentials.

## About this project

This project demonstrates backend development with ASP.NET Core, layered application design, REST API development, relational data modeling, authentication and authorization, real-time communication, and containerized deployment.
