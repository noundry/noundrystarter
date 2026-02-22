using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public interface INotificationService
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId, int limit = 10);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<Notification> CreateAsync(Notification notification);
    Task MarkAsReadAsync(Guid notificationId);
    Task MarkAllAsReadAsync(Guid userId);
}
