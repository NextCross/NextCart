using Microsoft.EntityFrameworkCore;
using SmartCart.Domain.Entities;

namespace SmartCart.Persistence.Context;

public class SmartCartDbContext : DbContext
{
    public SmartCartDbContext(DbContextOptions<SmartCartDbContext> options) : base(options)
    {
    }

    public DbSet<Store> Stores { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserSession> UserSessions { get; set; } = null!;
    public DbSet<OtpRequest> OtpRequests { get; set; } = null!;
    public DbSet<Cart> Carts { get; set; } = null!;
    public DbSet<CartTransaction> CartTransactions { get; set; } = null!;
    public DbSet<ReturnToken> ReturnTokens { get; set; } = null!;
    public DbSet<Admin> Admins { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<Device> Devices { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ApplyConfigurations(modelBuilder);
    }

    private void ApplyConfigurations(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartCartDbContext).Assembly);
    }
}
