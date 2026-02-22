using System.Data;
using Noundry.Guardian;
using Noundry.Tuxedo;
using Noundry.Tuxedo.Contrib;
using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public class CustomerService(IDbConnection db, ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        Guard.Against.DefaultStruct(id);
        return await db.GetAsync<Customer>(id);
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(int page = 1, int pageSize = 20)
    {
        Guard.Against.NegativeOrZero(page);
        Guard.Against.NegativeOrZero(pageSize);
        var offset = (page - 1) * pageSize;
        return await db.QueryAsync<Customer>(
            "SELECT * FROM customers WHERE is_active = true ORDER BY created_at DESC LIMIT @PageSize OFFSET @Offset",
            new { PageSize = pageSize, Offset = offset });
    }

    public async Task<IEnumerable<Customer>> SearchAsync(string? query, int page = 1, int pageSize = 20)
    {
        Guard.Against.NegativeOrZero(page);
        Guard.Against.NegativeOrZero(pageSize);
        var offset = (page - 1) * pageSize;

        if (string.IsNullOrWhiteSpace(query))
            return await GetAllAsync(page, pageSize);

        var searchTerm = $"%{query}%";
        return await db.QueryAsync<Customer>(
            @"SELECT * FROM customers
              WHERE is_active = true
                AND (LOWER(first_name) LIKE LOWER(@Search)
                  OR LOWER(last_name) LIKE LOWER(@Search)
                  OR LOWER(email) LIKE LOWER(@Search)
                  OR LOWER(company) LIKE LOWER(@Search))
              ORDER BY created_at DESC
              LIMIT @PageSize OFFSET @Offset",
            new { Search = searchTerm, PageSize = pageSize, Offset = offset });
    }

    public async Task<int> GetTotalCountAsync(string? query = null)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM customers WHERE is_active = true");

        var searchTerm = $"%{query}%";
        return await db.ExecuteScalarAsync<int>(
            @"SELECT COUNT(*) FROM customers
              WHERE is_active = true
                AND (LOWER(first_name) LIKE LOWER(@Search)
                  OR LOWER(last_name) LIKE LOWER(@Search)
                  OR LOWER(email) LIKE LOWER(@Search)
                  OR LOWER(company) LIKE LOWER(@Search))",
            new { Search = searchTerm });
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        Guard.Against.Null(customer);
        Guard.Against.NullOrWhiteSpace(customer.FirstName);
        Guard.Against.NullOrWhiteSpace(customer.Email);

        customer.Id = Guid.NewGuid();
        customer.Email = customer.Email.ToLowerInvariant();
        customer.CreatedAt = DateTime.UtcNow;

        await db.InsertAsync(customer);
        logger.LogInformation("Created customer {Email}", customer.Email);
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        Guard.Against.Null(customer);
        Guard.Against.DefaultStruct(customer.Id);

        customer.UpdatedAt = DateTime.UtcNow;
        await db.UpdateAsync(customer);
        return customer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        Guard.Against.DefaultStruct(id);
        var customer = await db.GetAsync<Customer>(id);
        if (customer == null) return false;

        customer.IsActive = false;
        customer.UpdatedAt = DateTime.UtcNow;
        await db.UpdateAsync(customer);
        logger.LogInformation("Soft-deleted customer {Id}", id);
        return true;
    }
}
