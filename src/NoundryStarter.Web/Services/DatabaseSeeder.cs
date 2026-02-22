using System.Data;
using Noundry.Tuxedo;
using Noundry.Tuxedo.Contrib;
using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public class DatabaseSeeder(IDbConnection db, ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync()
    {
        var existingUser = await db.QuerySingleOrDefaultAsync<User>(
            "SELECT * FROM users WHERE email = @Email LIMIT 1",
            new { Email = "admin@starter.noundry.app" });

        if (existingUser != null)
        {
            logger.LogInformation("Demo data already seeded, skipping");
            return;
        }

        logger.LogInformation("Seeding demo data...");

        // Create admin user
        var admin = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@starter.noundry.app",
            FirstName = "Admin",
            LastName = "User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await db.InsertAsync(admin);

        // Create regular user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@starter.noundry.app",
            FirstName = "Demo",
            LastName = "User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
            Role = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await db.InsertAsync(user);

        // Create sample customers
        var customers = new[]
        {
            new Customer { FirstName = "Alice", LastName = "Johnson", Email = "alice@example.com", Phone = "5551234567", Company = "Acme Corp", Status = "Active", CreatedByUserId = admin.Id },
            new Customer { FirstName = "Bob", LastName = "Smith", Email = "bob@example.com", Phone = "5559876543", Company = "TechStart Inc", Status = "Active", CreatedByUserId = admin.Id },
            new Customer { FirstName = "Carol", LastName = "Williams", Email = "carol@example.com", Company = "Design Studio", Status = "Active", CreatedByUserId = admin.Id },
            new Customer { FirstName = "David", LastName = "Brown", Email = "david@example.com", Phone = "5555551234", Status = "Inactive", CreatedByUserId = admin.Id },
            new Customer { FirstName = "Eva", LastName = "Martinez", Email = "eva@example.com", Company = "Global Solutions", Status = "Active", CreatedByUserId = user.Id },
        };

        foreach (var customer in customers)
        {
            customer.Id = Guid.NewGuid();
            customer.CreatedAt = DateTime.UtcNow;
            await db.InsertAsync(customer);
        }

        // Create sample notifications
        var notifications = new[]
        {
            new Notification { UserId = admin.Id, Title = "Welcome to NoundryStarter", Message = "Your application is up and running. Explore the dashboard to get started.", Type = "success" },
            new Notification { UserId = admin.Id, Title = "New customer added", Message = "Alice Johnson was added to your customer list.", Type = "info" },
            new Notification { UserId = user.Id, Title = "Welcome!", Message = "Welcome to NoundryStarter. Check out the customer management features.", Type = "success" },
        };

        foreach (var notification in notifications)
        {
            notification.Id = Guid.NewGuid();
            notification.CreatedAt = DateTime.UtcNow;
            await db.InsertAsync(notification);
        }

        logger.LogInformation("Demo data seeded: 2 users, {CustomerCount} customers, {NotificationCount} notifications",
            customers.Length, notifications.Length);
    }
}
