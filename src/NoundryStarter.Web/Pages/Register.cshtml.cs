using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Noundry.Guardian;
using NoundryStarter.Web.Models;
using NoundryStarter.Web.Services;

namespace NoundryStarter.Web.Pages;

[AllowAnonymous]
public class RegisterModel(IUserService userService, ILogger<RegisterModel> logger) : PageModel
{
    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            Guard.Against.NullOrWhiteSpace(Input.FirstName, message: "First name is required.");
            Guard.Against.NullOrWhiteSpace(Input.Email, message: "Email is required.");
            Guard.Against.NullOrWhiteSpace(Input.Password, message: "Password is required.");
            Guard.Against.InvalidLength(Input.Password, 8, 128, message: "Password must be at least 8 characters.");
            Guard.Against.Condition(
                Input.Password == Input.ConfirmPassword,
                nameof(Input.ConfirmPassword),
                "Passwords do not match.");
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }

        var existingUser = await userService.GetByEmailAsync(Input.Email);
        if (existingUser != null)
        {
            ErrorMessage = "An account with this email already exists.";
            return Page();
        }

        var user = new User
        {
            Email = Input.Email,
            FirstName = Input.FirstName,
            LastName = Input.LastName ?? "",
            Role = "User",
            IsActive = true
        };

        await userService.CreateAsync(user, Input.Password);
        logger.LogInformation("New user registered: {Email}", Input.Email);

        return RedirectToPage("/Login", new { registered = "true" });
    }

    public class RegisterInput
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
