using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace POS.Data.Context;

public class POSContextFactory : IDesignTimeDbContextFactory<POSContext>
{
    public POSContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<POSContext>();
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                   ?? "Server=(localdb)\\mssqllocaldb;Database=POS;Trusted_Connection=True;TrustServerCertificate=True;";
        builder.UseSqlServer(conn);
        return new POSContext(builder.Options);
    }
}
