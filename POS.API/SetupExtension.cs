using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Repositories.Implementations;
using POS.Repositories.Interfaces;
using POS.Repositories.Interfaces.SalesPage;
using POS.Services.Implementations;
using POS.Services.Interfaces;
using Serilog;
using System.Linq;
using System.Security.Cryptography;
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

        // CORS - Allow Angular frontend (configurable for Docker/nginx)
        var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? new[] { "http://localhost:4200", "http://localhost:4201" };
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAngularApp", policy =>
            {
                policy.WithOrigins(corsOrigins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        });

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // JWT Authentication
        var jwtSection = builder.Configuration.GetSection("Jwt");
        var jwtKey = jwtSection.GetValue<string>("Key");
        var jwtIssuer = jwtSection.GetValue<string>("Issuer");
        var jwtAudience = jwtSection.GetValue<string>("Audience");

        if (!string.IsNullOrEmpty(jwtKey))
        {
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
            });
        }
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                        builder.Configuration["ConnectionStrings:DefaultConnection"];
        builder.Services.AddDbContext<POSContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddAutoMapper(
            AppDomain.CurrentDomain.GetAssemblies()
        );
        //Repositories
        builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        builder.Services.AddScoped<ISettingsRepository, SettingsRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ISalesPageRepository, SalesPageRepository>();
        builder.Services.AddScoped<IGenericRepository<Category, CategoryDto>, CategoryRepository>();
        builder.Services.AddScoped<ITablesRepository, TablesRepository>();
        builder.Services.AddScoped<ISaleRepository, SaleRepository>();
        builder.Services.AddScoped<ICashClosureRepository, CashClosureRepository>();

        //Servivces
        builder.Services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ISettingsService,SettingsService>();
        builder.Services.AddScoped<ISalesPageService, SalesPageService>();
        builder.Services.AddScoped<ISaleService, SaleService>();
        builder.Services.AddScoped<ITablesService, TablesService>();
        builder.Services.AddScoped<ICashClosureService, CashClosureService>();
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

            // Permissions
            if (!context.Permissions.Any())
            {
                var entities = new[] { "USER", "ROLE", "PERMISSION", "CATEGORY", "PRODUCT", "SALE", "SETTING", "AUDITLOG" };
                var actions = new[] { "CREATE", "READ", "UPDATE", "DELETE" };
                var permissions = new List<Permission>();
                foreach (var e in entities)
                {
                    foreach (var a in actions)
                    {
                        permissions.Add(new Permission
                        {
                            Id = Guid.NewGuid(),
                            Code = $"{e}_{a}",
                            Name = $"{a} {e.ToLower()}",
                            Description = $"{a} {e} permission"
                        });
                    }
                }
                context.Permissions.AddRange(permissions);
                context.SaveChanges();
            }

            // Role: Administrator
            Role adminRole;
            if (!context.Roles.Any(r => r.Name == "Administrator"))
            {
                adminRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = "Administrator",
                    Description = "Administrator role",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };
                context.Roles.Add(adminRole);
                context.SaveChanges();
            }
            else
            {
                adminRole = context.Roles.First(r => r.Name == "Administrator");
            }

            // Assign all permissions to admin role
            if (!context.RolePermissions.Any(rp => rp.RoleId == adminRole.Id))
            {
                var allPermissions = context.Permissions.ToList();
                var rolePerms = allPermissions.Select(p => new RolePermission { RoleId = adminRole.Id, PermissionId = p.Id }).ToList();
                context.RolePermissions.AddRange(rolePerms);
                context.SaveChanges();
            }

            // Create admin user with all permissions
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                string Hash(string password)
                {
                    using var sha = SHA256.Create();
                    var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                    return Convert.ToBase64String(bytes);
                }

                var adminUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@local",
                    PasswordHash = Hash("Admin123!"),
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
                    //Comida

                    var product = new List<Product>() {
                    //Tortas
                    { new Product { Id = Guid.NewGuid(),  ImageUrl="https://upload.wikimedia.org/wikipedia/commons/b/bb/Torta_Cubana.jpg", Code = "Torta1", Name = "Torta Cubana", Description = "Sample", Price = 80m, Cost = 5m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://media.istockphoto.com/id/1072254522/es/foto/s%C3%A1ndwich-de-jam%C3%B3n-mexicana-torta.jpg?s=612x612&w=0&k=20&c=FHD0dEy7aLNoMmeF7p7yMt-6vadP8mkRqF4h4BtQBsg=", Code = "Torta2", Name = "Tortas Mexicanas", Description = "Sample2", Price = 100m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.shutterstock.com/image-photo/torta-de-suadero-mexico-type-260nw-2272204057.jpg", Code = "Torta3", Name = "Torta suadero", Description = "Sample2", Price = 120m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTDavFRJmKR2T9jyJkrq8lRoUNWF-PPi0nrsur5zHQYBgeZjdqj1OQfJOg&s=10", Code = "Torta4", Name = "Torta chilaquiles", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat1.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    
                    //Hamurguesas    
                        
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTA3qUm-ofr97xj_W9zmEGAjeZsRimjLD6hLQYjwIilbQ&s=10", Code = "Torta5", Name = "Sencilla", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.burgerfi.com/wp-content/uploads/2025/01/classic-meat-burger-with-fries-scaled.webp", Code = "Torta6", Name = "Eanchera", Description = "Sample2", Price = 180m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSXaWcizMuHTt8qOj_jQViXHyIUvw0tgejYi0bAVhlCNfKvUYQ6JUyqr4lr&s=10", Code = "Torta7", Name = "Doble", Description = "Sample2", Price = 200m, Cost = 12m, CategoryId = cat2.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},


                    //Burritos
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://rumbameats.com/wp-content/uploads/2025/11/Thai-Beef-Cheek-Burritos.jpg", Code = "Torta8", Name = "Barbacoa", Description = "Sample2", Price = 100m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    {new Product { Id = Guid.NewGuid(),  ImageUrl="https://www.infobae.com/resizer/v2/LL7KGOM7VZFPZP4I6NCWUYZPUQ.jpg?auth=f96b70d3af64d8350e90eba7b1b70c08ed192ae09a269219074c1dcc8e0739fe&smart=true&width=1200&height=1200&quality=85g", Code = "Torta9", Name = "Mexicana", Description = "Sample2", Price = 150m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    { new Product { Id = Guid.NewGuid(),  ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ74eTmnCARpDqlcUNNi_dEorb_92P9TYNoWmre5vy97pcXJbdhNSf07Gik&s=10", Code = "Torta10", Name = "Mega Chipotle", Description = "Sample2", Price = 220m, Cost = 12m, CategoryId = cat3.Id, IsActive = true, CreatedDate = DateTime.UtcNow }},
                    //Bebidas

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
            if (!context.Tables.Any(t => t.Name != "Default"))
            {
                var table=new List<Tables>()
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

                // Sales & SaleDetails (sample)
            if (!context.Sales.Any())
            {
                var user = context.Users.FirstOrDefault(u => u.Username == "admin");
                var product = context.Products.FirstOrDefault();

                var table = context.Tables.FirstOrDefault(u => u.Name == "Mesa 1");
                if (user != null && product != null && table!=null )
                {
                    var sale = new Sale
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Subtotal = product.Price,
                        Tax = 0m,
                        Table= table,
                        TableId= table.Id,
                        Total = product.Price,
                        PaymentMethod = "Cash",
                        Status = SaleStatus.PAID,
                        CreatedDate = DateTime.UtcNow
                    };
                    context.Sales.Add(sale);
                    context.SaveChanges();

                    var saleDetail = new SaleDetail
                    {
                        Id = Guid.NewGuid(),
                        SaleId = sale.Id,
                        ProductId = product.Id,
                        Quantity = 1,
                        UnitPrice = product.Price,
                        Subtotal = product.Price
                    };
                    context.SaleDetails.Add(saleDetail);
                    context.SaveChanges();
                }
            }

            // Audit log sample
            if (!context.AuditLogs.Any())
            {
                context.AuditLogs.Add(new AuditLog { Id = Guid.NewGuid(), Action = "Seed", EntityName = "System", EntityId = null, UserId = null, CreatedDate = DateTime.UtcNow });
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

        // Redirect root to swagger UI so visiting / opens the API docs in development
        app.MapGet("/", () => Results.Redirect("/swagger"));
    }

}
