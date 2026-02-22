using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoundryStarter.Web.Models;
using NoundryStarter.Web.Services;

namespace NoundryStarter.Web.Pages.Dashboard;

public class IndexModel(
    ICustomerService customerService,
    IUserService userService,
    INotificationService notificationService) : PageModel
{
    public string UserName { get; set; } = "User";
    public int TotalCustomers { get; set; }
    public int ActiveCustomers { get; set; }
    public int TotalUsers { get; set; }
    public int UnreadNotifications { get; set; }
    public IEnumerable<Customer> RecentCustomers { get; set; } = [];
    public IEnumerable<Notification> Notifications { get; set; } = [];

    public async Task OnGetAsync()
    {
        UserName = User.FindFirst(ClaimTypes.Name)?.Value ?? "User";
        var userIdStr = User.FindFirst("app_user_id")?.Value;

        var customerCount = await customerService.GetTotalCountAsync();
        TotalCustomers = customerCount;
        ActiveCustomers = customerCount;
        TotalUsers = await userService.GetTotalCountAsync();
        RecentCustomers = await customerService.GetAllAsync(1, 5);

        if (Guid.TryParse(userIdStr, out var userId))
        {
            UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
            Notifications = await notificationService.GetByUserIdAsync(userId, 5);
        }
    }
}
