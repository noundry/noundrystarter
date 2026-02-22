using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoundryStarter.Web.Models;
using NoundryStarter.Web.Services;

namespace NoundryStarter.Web.Pages.Settings;

public class IndexModel(IUserService userService) : PageModel
{
    [BindProperty]
    public ProfileInput ProfileInput { get; set; } = new();

    [BindProperty]
    public PasswordInput PasswordInput { get; set; } = new();

    public User? CurrentUser { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string? success = null)
    {
        SuccessMessage = success;
        await LoadUserAsync();

        if (CurrentUser != null)
        {
            ProfileInput.FirstName = CurrentUser.FirstName;
            ProfileInput.LastName = CurrentUser.LastName;
            ProfileInput.Email = CurrentUser.Email;
        }
    }

    public async Task<IActionResult> OnPostUpdateProfileAsync()
    {
        await LoadUserAsync();
        if (CurrentUser == null) return RedirectToPage("/Login");

        CurrentUser.FirstName = ProfileInput.FirstName;
        CurrentUser.LastName = ProfileInput.LastName ?? "";
        CurrentUser.Email = ProfileInput.Email;
        await userService.UpdateAsync(CurrentUser);

        return RedirectToPage(new { success = "Profile updated successfully." });
    }

    public async Task<IActionResult> OnPostChangePasswordAsync()
    {
        await LoadUserAsync();
        if (CurrentUser == null) return RedirectToPage("/Login");

        if (PasswordInput.NewPassword.Length < 8)
        {
            ErrorMessage = "New password must be at least 8 characters.";
            return Page();
        }

        if (PasswordInput.NewPassword != PasswordInput.ConfirmPassword)
        {
            ErrorMessage = "New passwords do not match.";
            return Page();
        }

        var success = await userService.ChangePasswordAsync(
            CurrentUser.Id, PasswordInput.CurrentPassword, PasswordInput.NewPassword);

        if (!success)
        {
            ErrorMessage = "Current password is incorrect.";
            return Page();
        }

        return RedirectToPage(new { success = "Password changed successfully." });
    }

    private async Task LoadUserAsync()
    {
        var userIdStr = User.FindFirst("app_user_id")?.Value;
        if (Guid.TryParse(userIdStr, out var userId))
            CurrentUser = await userService.GetByIdAsync(userId);
    }
}

public class ProfileInput
{
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string Email { get; set; } = string.Empty;
}

public class PasswordInput
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
