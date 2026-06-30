# POS.API — REST API

ASP.NET Core 9 Web API para sistema de punto de venta (POS) de restaurante. Arquitectura N-capas con EF Core, JWT, y SQL Server.

## Stack

| Tecnología | Versión |
|---|---|
| .NET | 9 |
| ASP.NET Core | 9 |
| EF Core | 8 |
| SQL Server | 2022 (Docker) |
| AutoMapper | 12 |
| Serilog | (consola + archivo rotativo) |
| JWT Bearer | Autenticación |

## Solución (5 proyectos)

| Proyecto | Rol |
|---|---|
| `POS.API` | Controladores, middleware, DI, JWT, Swagger |
| `POS.Domain` | Entidades, DTOs, Enums, `OperationResult<T>`, `PagedResult<T>` |
| `POS.Data` | DbContext (`POSContext`), migraciones, SQL Server |
| `POS.Repositories` | Patrón repositorio genérico + específicos |
| `POS.Services` | Lógica de negocio genérica + específica |

## Endpoints principales

| Controller | Ruta | Descripción |
|---|---|---|
| `AuthController` | `POST /api/Auth/login` | Login público, retorna JWT |
| `UsersController` | `/api/Users` | CRUD usuarios |
| `RolesController` | `/api/Roles` | CRUD roles |
| `PermissionsController` | `/api/Permissions` | CRUD permisos |
| `CategoriesController` | `/api/Categories` | CRUD categorías |
| `ProductsController` | `/api/Products` | CRUD productos |
| `TablesController` | `/api/Tables` | CRUD mesas |
| `SalesController` | `/api/Sales` | CRUD ventas |
| `SaleDetailsController` | `/api/SaleDetails` | CRUD detalle ventas |
| `SettingsController` | `/api/Settings` | CRUD + GET `/AllSettings` |
| `AuditLogsController` | `/api/AuditLogs` | CRUD auditoría |
| `SalesPageController` | `/api/SalesPage` | GET `/CategoriesProducts` para frontend POS |
| `CashClosureController` | `/api/CashClosure` | Dashboard, historial, detalle y creación de cortes de caja |
| `PingController` | `/api/Ping` | Health check |

## Desarrollo

```bash
cd Application\POS.API\POS.API
dotnet run
```

Con `dotnet run`, API disponible en `http://localhost:5067` o `https://localhost:7004` según perfil. Swagger en `/swagger`.

## Seed data
- Admin: `admin` / `Admin123!`
- Rol Administrador con todos los permisos
- Categorías: Tortas, Hamburguesas, Burritos, Bebidas
- 10 mesas (Mesa 1-10, DineIn) con posiciones X/Y
- Productos de ejemplo con precios
- Permisos sincronizados desde `PermissionConstants`, incluyendo corte de caja (`CashClosure.View`, `CashClosure.Create`)

## Imagen Docker

```bash
docker build -t ghcr.io/lfsalmon/pos-api:latest -f Application/POS.API/Dockerfile .
docker push ghcr.io/lfsalmon/pos-api:latest
```
