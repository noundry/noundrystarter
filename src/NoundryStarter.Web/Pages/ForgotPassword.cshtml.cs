using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NoundryStarter.Web.Pages;

[AllowAnonymous]
public class ForgotPasswordModel(ILogger<ForgotPasswordModel> logger) : PageModel
{
    [BindProperty]
    public string Email { get; set; } = string.Empty;

    public bool Submitted { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // In a real application, send a password reset email via Sanquhar
        // For the starter template, we just show the success message
        logger.LogInformation("Password reset requested for {Email}", Email);
        Submitted = true;
        return Page();
    }
}
