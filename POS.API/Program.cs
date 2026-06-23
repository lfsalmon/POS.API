using POS.API;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/clinic-history-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();
var builder = WebApplication.CreateBuilder(args);

// =======================
// 1. Add services
// =======================
builder.AddServices();

// =======================
// 2. Build app
// =======================
var app = builder.Build();

// =======================
// 3. Apply migrations
// =======================
app.ApplyMigrations();

// =======================
// 3.5 Apply seeds
// =======================
app.ApplySeeds();

// =======================
// 4. Configure pipeline
// =======================
app.ConfigurePipeline();

app.Run();
