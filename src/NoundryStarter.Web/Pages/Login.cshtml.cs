using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoundryStarter.Web.Services;

namespace NoundryStarter.Web.Pages;

[AllowAnonymous]
public class LoginModel(IUserService userService, ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public void OnGet(string? error, string? registered)
    {
        if (error == "no-email")
            ErrorMessage = "Your OAuth provider did not return an email address. Please try another sign-in method.";
        else if (error == "inactive")
            ErrorMessage = "Your account has been deactivated. Please contact an administrator.";

        if (registered == "true")
            SuccessMessage = "Account created successfully. Please sign in.";
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= "/Dashboard";

        var user = await userService.ValidateCredentialsAsync(Input.Email, Input.Password);
        if (user == null)
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }

        if (!user.IsActive)
        {
            ErrorMessage = "Your account has been deactivated.";
            return Page();
        }

        List<Claim> claims =
        [
            new("app_user_id", user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role),
            new("avatar_url", user.AvatarUrl ?? "")
        ];

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = Input.RememberMe,
                ExpiresUtc = Input.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : null
            });

        await userService.UpdateLastLoginAsync(user.Id);
        logger.LogInformation("User {Email} signed in", user.Email);

        return LocalRedirect(returnUrl);
    }

    public class LoginInput
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
