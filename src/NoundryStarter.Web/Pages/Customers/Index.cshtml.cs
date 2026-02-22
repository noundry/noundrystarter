using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoundryStarter.Web.Models;
using NoundryStarter.Web.Services;

namespace NoundryStarter.Web.Pages.Customers;

public class IndexModel(ICustomerService customerService) : PageModel
{
    private const int PageSize = 20;

    [BindProperty]
    public Customer NewCustomer { get; set; } = new();

    [BindProperty]
    public Customer EditCustomer { get; set; } = new();

    public IEnumerable<Customer> Customers { get; set; } = [];
    public string? SearchQuery { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync(string? q, int page = 1, string? success = null)
    {
        SearchQuery = q;
        CurrentPage = page < 1 ? 1 : page;
        SuccessMessage = success;

        var totalCount = await customerService.GetTotalCountAsync(q);
        TotalPages = (int)Math.Ceiling((double)totalCount / PageSize);

        Customers = await customerService.SearchAsync(q, CurrentPage, PageSize);
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        var userIdStr = User.FindFirst("app_user_id")?.Value;
        if (Guid.TryParse(userIdStr, out var userId))
            NewCustomer.CreatedByUserId = userId;

        await customerService.CreateAsync(NewCustomer);
        return RedirectToPage(new { success = "Customer created successfully." });
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        var existing = await customerService.GetByIdAsync(EditCustomer.Id);
        if (existing == null)
            return RedirectToPage(new { success = "Customer not found." });

        existing.FirstName = EditCustomer.FirstName;
        existing.LastName = EditCustomer.LastName;
        existing.Email = EditCustomer.Email;
        existing.Phone = EditCustomer.Phone;
        existing.Company = EditCustomer.Company;
        existing.Notes = EditCustomer.Notes;

        await customerService.UpdateAsync(existing);
        return RedirectToPage(new { success = "Customer updated successfully." });
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid customerId)
    {
        await customerService.DeleteAsync(customerId);
        return RedirectToPage(new { success = "Customer deleted successfully." });
    }
}
