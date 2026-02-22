# Architecture Guide

Understanding the NoundryStarter solution structure, patterns, and extension points.

## Solution Overview

```
NoundryStarter/
├── NoundryStarter.sln           # Solution file
├── global.json                   # .NET SDK version pin
├── nuget.config                  # Package sources
├── noundry.json                  # Noundry Engine config
└── src/
    └── NoundryStarter.Web/       # Main web application
```

## Project Structure

```
NoundryStarter.Web/
├── Models/                 # Domain entities
│   ├── User.cs            # User account
│   ├── UserProfile.cs     # Extended user info
│   ├── Customer.cs        # Business entity
│   └── Notification.cs    # User notifications
├── Services/              # Business logic
│   ├── IUserService.cs    # User operations interface
│   ├── UserService.cs     # User operations impl
│   ├── ICustomerService.cs
│   ├── CustomerService.cs
│   ├── IEmailService.cs
│   ├── EmailService.cs
│   └── DatabaseSeeder.cs  # Dev data seeding
├── Pages/                 # Razor Pages
│   ├── Shared/            # Layouts
│   ├── Dashboard/         # Dashboard feature
│   ├── Customers/         # Customer CRUD
│   └── Settings/          # User settings
├── Styles/                # CSS/Tailwind
├── wwwroot/               # Static files
└── Program.cs             # App configuration
```

## Key Patterns

### 1. Entity Pattern (Noundry.Tuxedo.Bowtie)

Entities use Bowtie attributes for schema generation:

```csharp
[Table("customers")]
public class Customer
{
    [ExplicitKey]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("email", MaxLength = 255)]
    [Index("IX_Customers_Email", IsUnique = true)]
    public string Email { get; set; } = string.Empty;

    [Column("status")]
    [DefaultValue("Active")]
    public string Status { get; set; } = "Active";

    [Computed]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
```

**Key attributes:**
- `[Table]` - Maps to database table
- `[Column]` - Column name and constraints
- `[ExplicitKey]` - Primary key (non-auto-increment)
- `[Index]` - Database indexes
- `[DefaultValue]` - Default column values
- `[Computed]` - Read-only calculated properties

### 2. Service Pattern (Noundry.Tuxedo QueryBuilder)

Services use the QueryBuilder for type-safe database operations:

```csharp
public class CustomerService : ICustomerService
{
    private readonly IDbConnection _connection;

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await new QueryBuilder<Customer>()
            .SelectAll()
            .Where(c => c.Id == id)
            .SingleOrDefaultAsync(_connection);
    }

    public async Task<IEnumerable<Customer>> SearchAsync(string? query)
    {
        var builder = new QueryBuilder<Customer>()
            .SelectAll()
            .Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            builder = builder.And(c =>
                c.Email.Contains(query) ||
                c.FirstName.Contains(query));
        }

        return await builder
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(_connection);
    }
}
```

### 3. UI Component Pattern (Noundry.UI)

**CRITICAL**: Always use Noundry.UI TagHelpers instead of raw HTML/Tailwind.

See [UI-GUIDELINES.md](./UI-GUIDELINES.md) for the complete list of required component mappings.

```html
<!-- CORRECT: Use Noundry.UI components -->
<noundry-stat-card label="Users" value="1,234" icon="users" variant="primary" />
<noundry-button variant="primary" type="submit">Save</noundry-button>
<noundry-text-input asp-for="Email" label="Email" type="email" />
<noundry-table striped="true" hoverable="true">...</noundry-table>
<noundry-alert type="error">Error message</noundry-alert>

<!-- WRONG: Do not hand-roll components -->
<button class="bg-indigo-600 text-white px-4 py-2...">Save</button>
<input type="text" class="border rounded px-4 py-2..." />
```

### 4. Razor Page Pattern

Each page consists of:
- `.cshtml` - Markup and Razor syntax
- `.cshtml.cs` - Page model with handlers

```csharp
public class IndexModel : PageModel
{
    [BindProperty]
    public Customer NewCustomer { get; set; } = new();

    public IEnumerable<Customer> Customers { get; set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        Customers = await _customerService.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        await _customerService.CreateAsync(NewCustomer);
        return RedirectToPage();
    }
}
```

### 4. Alpine.js Integration

Page-specific JavaScript uses namespaced modules:

```javascript
window.NoundryStarter = window.NoundryStarter || {};
window.NoundryStarter.Customers = {
    editCustomer() {
        return {
            customer: { Id: '', Email: '' },
            init() {
                window.addEventListener('edit-customer', (e) => {
                    this.customer = e.detail;
                    this.$dispatch('open-modal', 'edit-customer');
                });
            }
        };
    }
};
```

## Package Relationships

```
┌─────────────────────────────────────────────────────────────────┐
│                         Application                              │
├─────────────────────────────────────────────────────────────────┤
│  Noundry.UI          │  Noundry.Authnz      │  Noundry.Sanquhar │
│  (UI Components)     │  (OAuth)             │  (Email)          │
├─────────────────────────────────────────────────────────────────┤
│  Noundry.TagHelpers  │  Noundry.RazorHelpers                    │
│  (Razor Tags)        │  (Page Utilities)                        │
├─────────────────────────────────────────────────────────────────┤
│  Noundry.Tailbreeze                                              │
│  (Tailwind CSS v4)                                               │
├─────────────────────────────────────────────────────────────────┤
│  Noundry.Tuxedo  ─────►  Noundry.Tuxedo.Bowtie                  │
│  (ORM)                   (Migrations)                            │
│                     └────►  Noundry.Tuxedo.Cufflink             │
│                            (Seeding)                             │
│                     └────►  Noundry.Tuxedo.Exceptions           │
│                            (Error Messages)                      │
├─────────────────────────────────────────────────────────────────┤
│  Noundry.Guardian    │  Noundry.DotEnvX                          │
│  (Validation)        │  (Environment)                            │
└─────────────────────────────────────────────────────────────────┘
```

## Data Flow

### Request → Response Flow

```
HTTP Request
    │
    ▼
┌──────────────────┐
│   Middleware     │  Rate Limiting, CORS, Security Headers
├──────────────────┤
│    Session       │  User authentication state
├──────────────────┤
│   Razor Page     │  OnGet/OnPost handlers
├──────────────────┤
│    Service       │  Business logic
├──────────────────┤
│  QueryBuilder    │  Database operations
├──────────────────┤
│   PostgreSQL     │  Data storage
└──────────────────┘
```

### Authentication Flow

```
Login Page
    │
    ├──► Email/Password ──► UserService.ValidatePassword() ──► Session
    │
    └──► OAuth Button ──► Provider ──► Callback ──► Session
```

## Extension Points

### Adding a New Entity

1. Create model in `Models/`:
   ```csharp
   [Table("products")]
   public class Product { ... }
   ```

2. Create service in `Services/`:
   ```csharp
   public interface IProductService { ... }
   public class ProductService : IProductService { ... }
   ```

3. Register in `Program.cs`:
   ```csharp
   builder.Services.AddScoped<IProductService, ProductService>();
   ```

4. Create pages in `Pages/Products/`

### Adding a New OAuth Provider

1. Configure in `appsettings.json`:
   ```json
   "OAuth": {
     "Providers": {
       "newprovider": {
         "ClientId": "${NEWPROVIDER_CLIENT_ID}",
         "ClientSecret": "${NEWPROVIDER_CLIENT_SECRET}"
       }
     }
   }
   ```

2. Add to `.env.example`:
   ```env
   NEWPROVIDER_CLIENT_ID=
   NEWPROVIDER_CLIENT_SECRET=
   ```

### Adding Custom Middleware

In `Program.cs` after `app.UseRouting()`:
```csharp
app.Use(async (context, next) =>
{
    // Custom logic here
    await next();
});
```

## Security Considerations

### Authentication
- Session-based with 30-minute timeout
- HttpOnly, Secure cookies
- BCrypt password hashing

### CSRF Protection
- Anti-forgery tokens on all forms
- `X-CSRF-TOKEN` header validation

### Rate Limiting
- 100 requests/minute standard
- 50 requests/minute for sensitive endpoints
- 200 requests/minute global limit

### Security Headers
- X-Content-Type-Options: nosniff
- X-Frame-Options: DENY
- X-XSS-Protection: 1; mode=block
- Referrer-Policy: strict-origin-when-cross-origin
- HSTS: 365 days (production)

## Configuration Hierarchy

```
1. Environment Variables (.env via DotEnvX)
       ▼
2. appsettings.{Environment}.json
       ▼
3. appsettings.json
       ▼
4. Code defaults
```

Environment variables with `${VAR_NAME}` syntax are replaced at runtime.

## Database Schema Management

Bowtie automatically manages schema based on entity attributes:

1. On startup, Bowtie scans for `[Table]` attributes
2. Compares with existing database schema
3. Generates and applies migration SQL
4. Logs all schema changes

To see what changes would be made:
```csharp
// In Program.cs, set to preview mode
bowtieMigrator.Preview = true;
```
