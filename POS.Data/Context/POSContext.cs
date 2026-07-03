using Microsoft.EntityFrameworkCore;
using POS.Domain.Models;

namespace POS.Data.Context;

public class POSContext : DbContext
{
    public POSContext(DbContextOptions<POSContext> options) : base(options) { }

    public override int SaveChanges()
    {
        SetSaleUpdatedDates();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetSaleUpdatedDates();
        return base.SaveChangesAsync(cancellationToken);
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;

    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;

    public DbSet<Tables> Tables{ get; set; } = null!;
    public DbSet<Sale> Sales { get; set; } = null!;
    public DbSet<SaleDetail> SaleDetails { get; set; } = null!;

    public DbSet<Setting> Settings { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<CashClosure> CashClosures { get; set; } = null!;
    public DbSet<CashClosurePaymentSummary> CashClosurePaymentSummaries { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);

        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role).WithMany(r => r.RolePermissions).HasForeignKey(rp => rp.RoleId);
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission).WithMany(p => p.RolePermissions).HasForeignKey(rp => rp.PermissionId);

        modelBuilder.Entity<SaleDetail>()
            .HasOne(sd => sd.Sale).WithMany(s => s.Details).HasForeignKey(sd => sd.SaleId);
        modelBuilder.Entity<SaleDetail>()
            .HasOne(sd => sd.Product).WithMany(p => p.SaleDetails).HasForeignKey(sd => sd.ProductId);

        modelBuilder.Entity<Sale>()
            .Property(s => s.Folio)
            .UseIdentityColumn();

        modelBuilder.Entity<Sale>()
            .HasOne(rp => rp.Table).WithMany(p => p.Sales).HasForeignKey(rp => rp.TableId)
            .OnDelete(DeleteBehavior.SetNull);


        modelBuilder.Entity<Sale>()
            .HasIndex(s => s.Folio)
            .IsUnique();
        modelBuilder.Entity<Sale>()
            .Property(s => s.Status)
            .HasConversion<string>();
        modelBuilder.Entity<Sale>()
            .Property(s => s.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<Sale>()
            .HasIndex(s => new { s.TableId, s.Status })
            .HasFilter("[Status] = 'PENDING' AND [TableId] IS NOT NULL")
            .IsUnique();

        modelBuilder.Entity<CashClosure>()
            .Property(c => c.Folio)
            .UseIdentityColumn();

        modelBuilder.Entity<CashClosure>()
            .HasIndex(c => c.Folio)
            .IsUnique();

        modelBuilder.Entity<CashClosure>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CashClosurePaymentSummary>()
            .HasOne(p => p.CashClosure)
            .WithMany(c => c.PaymentSummaries)
            .HasForeignKey(p => p.CashClosureId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private void SetSaleUpdatedDates()
    {
        var updatedAt = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<Sale>().Where(entry => entry.State == EntityState.Modified))
        {
            entry.Entity.UpdatedDate = updatedAt;
        }
    }
}
