using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public interface ICustomerService
{
    Task<Customer?> GetByIdAsync(Guid id);
    Task<IEnumerable<Customer>> GetAllAsync(int page = 1, int pageSize = 20);
    Task<IEnumerable<Customer>> SearchAsync(string? query, int page = 1, int pageSize = 20);
    Task<int> GetTotalCountAsync(string? query = null);
    Task<Customer> CreateAsync(Customer customer);
    Task<Customer> UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(Guid id);
}
