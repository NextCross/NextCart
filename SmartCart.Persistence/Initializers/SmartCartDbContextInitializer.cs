using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartCart.Domain.Entities;
using SmartCart.Persistence.Context;

namespace SmartCart.Persistence.Initializers;

public class SmartCartDbContextInitializer
{
    private readonly SmartCartDbContext _context;
    private readonly ILogger<SmartCartDbContextInitializer> _logger;

    public SmartCartDbContextInitializer(SmartCartDbContext context, ILogger<SmartCartDbContextInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        try
        {
            if (_context.Database.IsSqlServer())
            {
                await _context.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initializing the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            if (_context.Stores.Any())
                return;

            var store = new Store
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Demo Store",
                Code = "DEMO-001",
                Address = "123 Main Street",
                IsActive = true
            };

            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            var cart1 = new Cart
            {
                Id = Guid.NewGuid().ToString(),
                StoreId = store.Id,
                CartCode = "CART-001",
                Status = Domain.Enums.CartStatus.Available,
                Label = "Cart 1"
            };

            var cart2 = new Cart
            {
                Id = Guid.NewGuid().ToString(),
                StoreId = store.Id,
                CartCode = "CART-002",
                Status = Domain.Enums.CartStatus.Available,
                Label = "Cart 2"
            };

            _context.Carts.AddRange(cart1, cart2);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Database seed completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
