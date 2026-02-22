using System.Data;
using Noundry.Guardian;
using Noundry.Tuxedo;
using Noundry.Tuxedo.Contrib;
using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public class NotificationService(IDbConnection db) : INotificationService
{
    public async Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId, int limit = 10)
    {
        Guard.Against.DefaultStruct(userId);
        return await db.QueryAsync<Notification>(
            "SELECT * FROM notifications WHERE user_id = @UserId ORDER BY created_at DESC LIMIT @Limit",
            new { UserId = userId, Limit = limit });
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        Guard.Against.DefaultStruct(userId);
        return await db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM notifications WHERE user_id = @UserId AND is_read = false",
            new { UserId = userId });
    }

    public async Task<Notification> CreateAsync(Notification notification)
    {
        Guard.Against.Null(notification);
        Guard.Against.DefaultStruct(notification.UserId);
        Guard.Against.NullOrWhiteSpace(notification.Title);

        notification.Id = Guid.NewGuid();
        notification.CreatedAt = DateTime.UtcNow;

        await db.InsertAsync(notification);
        return notification;
    }

    public async Task MarkAsReadAsync(Guid notificationId)
    {
        Guard.Against.DefaultStruct(notificationId);
        await db.ExecuteAsync(
            "UPDATE notifications SET is_read = true WHERE id = @Id",
            new { Id = notificationId });
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        Guard.Against.DefaultStruct(userId);
        await db.ExecuteAsync(
            "UPDATE notifications SET is_read = true WHERE user_id = @UserId AND is_read = false",
            new { UserId = userId });
    }
}
