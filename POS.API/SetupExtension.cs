using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using POS.API.Realtime.Hubs;
using POS.API.Realtime.Services;
using POS.Data.Context;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Helpers;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Repositories.Implementations;
using POS.Repositories.Interfaces;
using POS.Repositories.Interfaces.SalesPage;
using POS.Services.Implementations;
using POS.Services.Interfaces;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;

namespace POS.API;

public static class SetupExtension
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        // Serilog
        builder.Host.UseSerilog();

        // Controllers with JSON configuration
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler =
                    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(allowIntegerValues: false));
            });

        // CORS - Only needed for development (ng serve on localhost:4200)
        // In production, NGINX serves Angular and proxies /api to the backend (same origin)
        var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        var corsEnabled = corsOrigins?.Length > 0;
        if (corsEnabled)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp", policy =>
                {
                    policy.WithOrigins(corsOrigins!)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials();
                });
            });
        }

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddSignalR()
            .AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.ReferenceHandler =
                    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            });

        // JWT Authentication
        var jwtSection = builder.Configuration.GetSection("Jwt");
        var jwtKey = jwtSection.GetValue<string>("Key")
            ?? throw new InvalidOperationException(
                "JWT Key is not configured. Set Jwt:Key in appsettings, environment variables, or user secrets.");
        var jwtIssuer = jwtSection.GetValue<string>("Issuer");
        var jwtAudience = jwtSection.GetValue<string>("Audience");

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = builder.Environment.IsProduction();
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateLifetime = true
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;

                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/api/realtime/pos"))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                }
            };
        });

        // Authorization Policies from PermissionConstants
        builder.Services.AddAuthorization(options =>
        {
            foreach (var permission in PermissionConstants.GetAll())
            {
                options.AddPolicy(permission, policy =>
                    policy.RequireClaim(CustomClaimTypes.Permission, permission));
            }
        });

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. Set it in appsettings, environment variables, or user secrets.");
        builder.Services.AddDbContext<POSContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddAutoMapper(
            AppDomain.CurrentDomain.GetAssemblies()
        );

        // HttpContext accessor for CurrentUserService
        builder.Services.AddHttpContextAccessor();

        // CurrentUserService (scoped per request)
        builder.Services.AddScoped<ICurrentUserService>(sp =>
        {
            var httpContext = sp.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>().HttpContext;
            var user = httpContext?.User ?? new System.Security.Claims.ClaimsPrincipal();
            return new CurrentUserService(user);
        });

        //Repositories
        builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        builder.Services.AddScoped<ISettingsRepository, SettingsRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ISalesPageRepository, SalesPageRepository>();
        builder.Services.AddScoped<IGenericRepository<Category, CategoryDto>, CategoryRepository>();
        builder.Services.AddScoped<ITablesRepository, TablesRepository>();
        builder.Services.AddScoped<ISaleRepository, SaleRepository>();
        builder.Services.AddScoped<ICashClosureRepository, CashClosureRepository>();

        //Services
        builder.Services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IAuditService, AuditService>();
        builder.Services.AddScoped<ISettingsService, SettingsService>();
        builder.Services.AddScoped<ISalesPageService, SalesPageService>();
        builder.Services.AddScoped<ISaleService, SaleService>();
        builder.Services.AddScoped<ITablesService, TablesService>();
        builder.Services.AddScoped<ICashClosureService, CashClosureService>();
        builder.Services.AddScoped<IRealtimeService, RealtimeService>();
    }

    public static void ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<POSContext>();

        try
        {
            Log.Information("Applying database migrations...");
            dbContext.Database.Migrate();
            Log.Information("Database up to date");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Error applying database migrations");
            throw;
        }
    }

    public static void ApplySeeds(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<POSContext>();

        try
        {
            Log.Information("Seeding database...");

            // Sync permissions from PermissionConstants
            var allPermissionCodes = PermissionConstants.GetAll().ToList();
            var existingPermissions = context.Permissions.ToDictionary(p => p.Code);

            foreach (var code in allPermissionCodes)
            {
                if (existingPermissions.TryGetValue(code, out var existing))
                {
                    existing.Name = GetPermissionDisplayName(code);
                    existing.Description = $"{GetPermissionDisplayName(code)} permission";
                }
                else
                {
                    context.Permissions.Add(new Permission
                    {
                        Id = Guid.NewGuid(),
                        Code = code,
                        Name = GetPermissionDisplayName(code),
                        Description = $"{GetPermissionDisplayName(code)} permission"
                    });
                }
            }
            context.SaveChanges();

            // Reload all permissions after sync
            var allPermissions = context.Permissions.ToList();
            var permDict = allPermissions.ToDictionary(p => p.Code);

            // Roles definitions
            var roles = new Dictionary<string, string[]>
            {
                ["Administrador"] = allPermissionCodes.ToArray(),
                ["Gerente"] = new[]
                {
                    PermissionConstants.Dashboard_View,
                    PermissionConstants.Products_View, PermissionConstants.Products_Create, PermissionConstants.Products_Edit, PermissionConstants.Products_Delete,
                    PermissionConstants.Categories_View, PermissionConstants.Categories_Create, PermissionConstants.Categories_Edit, PermissionConstants.Categories_Delete,
                    PermissionConstants.Inventory_View, PermissionConstants.Inventory_Adjust,
                    PermissionConstants.Sales_View, PermissionConstants.Sales_Create, PermissionConstants.Sales_Cancel, PermissionConstants.Sales_Return, PermissionConstants.Sales_Discount,
                    PermissionConstants.Tables_View, PermissionConstants.Tables_Edit,
                    PermissionConstants.Customers_View, PermissionConstants.Customers_Create, PermissionConstants.Customers_Edit,
                    PermissionConstants.Reports_View, PermissionConstants.Reports_Export,
                    PermissionConstants.Settings_View,
                    PermissionConstants.Audit_View,
                    PermissionConstants.CashClosure_View, PermissionConstants.CashClosure_Create,
                },
                ["Vendedor"] = new[]
                {
                    PermissionConstants.Dashboard_View,
                    PermissionConstants.Products_View,
                    PermissionConstants.Tables_View,
                    PermissionConstants.Customers_View,
                    PermissionConstants.Sales_View, PermissionConstants.Sales_Create, PermissionConstants.Sales_Discount,
                }
            };

            foreach (var (roleName, rolePermissions) in roles)
            {
                var role = context.Roles.FirstOrDefault(r => r.Name == roleName);
                if (role is null)
                {
                    role = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = roleName,
                        Description = $"{roleName} role",
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };
                    context.Roles.Add(role);
                    context.SaveChanges();
                }

                var existingRolePerms = context.RolePermissions.Where(rp => rp.RoleId == role.Id).ToList();
                var existingPermissionIds = existingRolePerms.Select(rp => rp.PermissionId).ToHashSet();

                foreach (var permCode in rolePermissions)
                {
                    if (permDict.TryGetValue(permCode, out var permission) && !existingPermissionIds.Contains(permission.Id))
                    {
                        context.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
                    }
                }
            }
            context.SaveChanges();

            // Create admin user if not exists
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminRole = context.Roles.First(r => r.Name == "Administrador");
                var adminUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@local",
                    PasswordHash = PasswordHelper.Hash(app.Configuration["SeedPasswords:Admin"] ?? "Admin123!"),
                    FirstName = "System",
                    LastName = "Administrator",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
                context.Users.Add(adminUser);
                context.SaveChanges();

                context.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
                context.SaveChanges();
            }

            // Create gerente user if not exists
            if (!context.Users.Any(u => u.Username == "gerente"))
            {
                var gerenteRole = context.Roles.First(r => r.Name == "Gerente");
                var gerenteUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "gerente",
                    Email = "gerente@local",
                    PasswordHash = PasswordHelper.Hash(app.Configuration["SeedPasswords:Gerente"] ?? "Gerente123!"),
                    FirstName = "Gerente",
                    LastName = "Sistema",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
                context.Users.Add(gerenteUser);
                context.SaveChanges();

                context.UserRoles.Add(new UserRole { UserId = gerenteUser.Id, RoleId = gerenteRole.Id });
                context.SaveChanges();
            }

            // Create vendedor user if not exists
            if (!context.Users.Any(u => u.Username == "vendedor"))
            {
                var vendedorRole = context.Roles.First(r => r.Name == "Vendedor");
                var vendedorUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "vendedor",
                    Email = "vendedor@local",
                    PasswordHash = PasswordHelper.Hash(app.Configuration["SeedPasswords:Vendedor"] ?? "Vendedor123!"),
                    FirstName = "Vendedor",
                    LastName = "Sistema",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
                context.Users.Add(vendedorUser);
                context.SaveChanges();

                context.UserRoles.Add(new UserRole { UserId = vendedorUser.Id, RoleId = vendedorRole.Id });
                context.SaveChanges();
            }

            // Categories & Products
            if (!context.Categories.Any())
            {
                var cat1 = new Category { Id = Guid.NewGuid(), Name = "Tortas", Description = "Articulos de alimentos", IsActive = true };
                var cat2 = new Category { Id = Guid.NewGuid(), Name = "Hamburguesas", Description = "Articulos de alimentos", IsActive = true };
                var cat3 = new Category { Id = Guid.NewGuid(), Name = "Burritos", Description = "Articulos de alimentos", IsActive = true };
                var cat4 = new Category { Id = Guid.NewGuid(), Name = "Bebidas", Description = "Articulos de bebidas", IsActive = true };
                context.Categories.AddRange(cat1, cat2, cat3, cat4);
                context.SaveChanges();

                if (!context.Products.Any())
                {
                    var product = new List<Product>() {
                        { new Product { Id = Guid.NewGuid(),  ImageUrl="https://upload.wikimedia.org/wikipedia/commons/b/bb/Torta_Cubana.jpg", Code = "Torta1", Name = "Torta Cubana", Description = "Sample", Price = 80m, Cost = 5m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://media.istockphoto.com/id/1072254522/es/foto/s%C3%A1ndwich-de-jam%C3%B3n-mexicana-torta.jpg?s=612x612&w=0&k=20&c=FHD0dEy7aLNoMmeF7p7yMt-6vadP8mkRqF4h4BtQBsg=", Code = "Torta2", Name = "Tortas Mexicanas", Description = "Sample2", Price = 100m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.shutterstock.com/image-photo/torta-de-suadero-mexico-type-260nw-2272204057.jpg", Code = "Torta3", Name = "Torta suadero", Description = "Sample2", Price = 120m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTDavFRJmKR2T9jyJkrq8lRoUNWF-PPi0nrsur5zHQYBgeZjdqj1OQfJOg&s=10", Code = "Torta4", Name = "Torta chilaquiles", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTA3qUm-ofr97xj_W9zmEGAjeZsRimjLD6hLQYjwIilbQ&s=10", Code = "Torta5", Name = "Sencilla", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.burgerfi.com/wp-content/uploads/2025/01/classic-meat-burger-with-fries-scaled.webp", Code = "Torta6", Name = "Eanchera", Description = "Sample2", Price = 180m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSXaWcizMuHTt8qOj_jQViXHyIUvw0tgejYi0bAVhlCNfKvUYQ6JUyqr4lr&s=10", Code = "Torta7", Name = "Doble", Description = "Sample2", Price = 200m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://rumbameats.com/wp-content/uploads/2025/11/Thai-Beef-Cheek-Burritos.jpg", Code = "Torta8", Name = "Barbacoa", Description = "Sample2", Price = 100m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.infobae.com/resizer/v2/LL7KGOM7VZFPZP4I6NCWUYZPUQ.jpg?auth=f96b70d3af64d8350e90eba7b1b70c08ed192ae09a269219074c1dcc8e0739fe&smart=true&width=1200&height=1200&quality=85g", Code = "Torta9", Name = "Mexicana", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        { new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ74eTmnCARpDqlcUNNi_dEorb_92P9TYNoWmre5vy97pcXJbdhNSf07Gik&s=10", Code = "Torta10", Name = "Mega Chipotle", Description = "Sample2", Price = 220m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1554866585-cd94860890b7?w=400", Code = "BEB01", Name = "Coca-Cola (Lata)", Description = "Refresco de cola 355ml", Price = 20m, Cost = 10m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1629203851122-3726ec8cb81e?w=400", Code = "BEB02", Name = "Coca-Cola (Botella)", Description = "Refresco de cola 600ml", Price = 28m, Cost = 14m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1624517452488-0482c42d1b0a?w=400", Code = "BEB03", Name = "Sprite", Description = "Refresco de limón 355ml", Price = 20m, Cost = 10m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1621266873109-3b15303defb6?w=400", Code = "BEB04", Name = "Fanta Naranja", Description = "Refresco de naranja 355ml", Price = 20m, Cost = 10m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://www.los-mexicanos.es/wp-content/uploads/2025/02/horchata-agua-fresca-mexicana-300x300.jpg", Code = "BEB05", Name = "Agua de Horchata", Description = "Agua fresca de horchata 500ml", Price = 25m, Cost = 5m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://www.los-mexicanos.es/wp-content/uploads/2020/05/agua-de-jamaica-receta-300x300.jpg", Code = "BEB06", Name = "Agua de Jamaica", Description = "Agua fresca de jamaica 500ml", Price = 25m, Cost = 5m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1608271451701-3ea2c02cb7b1?w=400", Code = "BEB07", Name = "Jarritos Mandarina", Description = "Refresco de mandarina 600ml", Price = 22m, Cost = 11m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://jarritos.com/wp-content/uploads/2024/11/large_jarritos-grapefruit_24ct_can_front.jpg", Code = "BEB08", Name = "Jarritos Toronja", Description = "Refresco de toronja 600ml", Price = 22m, Cost = 11m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1608889825205-6d5c5809f18d?w=400", Code = "BEB09", Name = "Corona Extra", Description = "Cerveza ligera 355ml", Price = 35m, Cost = 15m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                        {new Product { Id = Guid.NewGuid(), ImageUrl="https://images.unsplash.com/photo-1618885472179-5e474019f2a9?w=400", Code = "BEB10", Name = "Modelo Especial", Description = "Cerveza tipo lager 355ml", Price = 35m, Cost = 15m, CategoryId = cat4.Id, IsActive = true, CreatedDate = DateTime.UtcNow }}
                    };
                    context.Products.AddRange(product);
                    context.SaveChanges();
                }
            }

            // Settings
            if (!context.Settings.Any())
            {
                context.Settings.AddRange(
                    new Setting { Id = Guid.NewGuid(), Key = "SiteName", Value = "Restaurante System", Description = "Application name" },
                    new Setting { Id = Guid.NewGuid(), Key = "Logo", Value = "....", Description = "Currency used" },
                    new Setting { Id = Guid.NewGuid(), Key = "Currency", Value = "MXM", Description = "Currency used" }
                );
                context.SaveChanges();
            }

            // Tables
            if (!context.Tables.Any(t => t.Name != "Default"))
            {
                var table = new List<Tables>()
                {
                    new Tables{ Name="Mesa 1" , Code="M01", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=200, Y=150 },
                    new Tables{ Name="Mesa 2" , Code="M02", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=600, Y=100 },
                    new Tables{ Name="Mesa 3" , Code="M03", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=400, Y=400 },
                    new Tables{ Name="Mesa 4" , Code="M04", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=800, Y=250 },
                    new Tables{ Name="Mesa 5" , Code="M05", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=150, Y=350 },
                    new Tables{ Name="Mesa 6" , Code="M06", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=700, Y=450 },
                    new Tables{ Name="Mesa 7" , Code="M07", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=300, Y=250 },
                    new Tables{ Name="Mesa 8" , Code="M08", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=900, Y=150 },
                    new Tables{ Name="Mesa 9" , Code="M09", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=100, Y=100 },
                    new Tables{ Name="Mesa 10" , Code="M10", TableStatus=TableStatus.Available, TableType=TableType.DineIn, X=500, Y=300 }
                };
                context.Tables.AddRange(table);
                context.SaveChanges();
            }

            Log.Information("Seeding finished");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error seeding database");
            throw;
        }
    }

    private static string GetPermissionDisplayName(string code)
    {
        var parts = code.Split('.');
        if (parts.Length != 2) return code;
        return $"{parts[1]} {parts[0]}";
    }

    public static void ConfigurePipeline(this WebApplication app)
    {
        // Global exception handler
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var error = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
                if (error != null)
                {
                    var ex = error.Error;
                    Log.Error(ex, "Unhandled exception");

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "An error occurred processing your request",
                        detail = app.Environment.IsDevelopment() ? ex.Message : null
                    });
                }
            });
        });

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        // CORS - Must be before Authorization
        app.UseCors("AllowAngularApp");

        // Authentication must come before Authorization
        app.UseAuthentication();

        app.UseAuthorization();

        // Map controllers
        app.MapControllers();
        app.MapHub<PosHub>("/api/realtime/pos");

        // Redirect root to swagger UI so visiting / opens the API docs in development
        app.MapGet("/", () => Results.Redirect("/swagger"));
    }
}
