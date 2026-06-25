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
| `AuthController` | `POST /api/auth/login` | Login público, retorna JWT |
| `UsersController` | `api/users` | CRUD usuarios |
| `RolesController` | `api/roles` | CRUD roles |
| `PermissionsController` | `api/permissions` | CRUD permisos |
| `CategoriesController` | `api/categories` | CRUD categorías |
| `ProductsController` | `api/products` | CRUD productos |
| `TablesController` | `api/tables` | CRUD mesas |
| `SalesController` | `api/sales` | CRUD ventas |
| `SaleDetailsController` | `api/saledetails` | CRUD detalle ventas |
| `SettingsController` | `api/settings` | CRUD + GET /AllSettings |
| `AuditLogsController` | `api/auditlogs` | CRUD auditoría |
| `SalesPageController` | `api/salespage` | GET /CategoriesProducts (frontend POS) |

## Desarrollo

```bash
cd Application\POS.API\POS.API
dotnet run
```

API disponible en `http://localhost:5000`. Swagger en `/swagger`.

## Seed data
- Admin: `admin` / `Admin123!`
- Rol Administrador con todos los permisos
- Categorías: Tortas, Hamburguesas, Burritos, Bebidas
- 4 mesas (Mesa 1-4, DineIn)
- Productos de ejemplo con precios

## Imagen Docker

```bash
docker build -t ghcr.io/lfsalmon/pos-api:latest -f Application/POS.API/Dockerfile .
docker push ghcr.io/lfsalmon/pos-api:latest
```
