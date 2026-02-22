using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public interface IUserService
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByProviderAsync(string provider, string providerId);
    Task<IEnumerable<User>> GetAllAsync(int page = 1, int pageSize = 20);
    Task<int> GetTotalCountAsync();
    Task<User> CreateAsync(User user, string? password = null);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
    Task<User?> ValidateCredentialsAsync(string email, string password);
    Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
    Task UpdateLastLoginAsync(Guid userId);
}
