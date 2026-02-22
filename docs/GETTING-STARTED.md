# Getting Started with NoundryStarter

A comprehensive guide to understanding, running, and extending the NoundryStarter template.

---

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Quick Start](#quick-start)
3. [Solution Structure](#solution-structure)
4. [Architecture Overview](#architecture-overview)
5. [Using the ND CLI](#using-the-nd-cli)
6. [Scaffolding New Features](#scaffolding-new-features)
7. [Understanding the Code](#understanding-the-code)
8. [Next Steps](#next-steps)

---

## Prerequisites

Before you begin, ensure you have the following installed:

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | 10.0+ | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0) |
| PostgreSQL | 14+ | [postgresql.org](https://www.postgresql.org/download/) |
| Node.js | 18+ | [nodejs.org](https://nodejs.org/) |
| Noundry CLI | Latest | `dotnet tool install -g Noundry.Cli` |

### Verify Installation

```bash
# Check .NET version
dotnet --version
# Expected: 10.0.x

# Check Node.js version
node --version
# Expected: v18.x or higher

# Check ND CLI
nd --version
# Expected: Noundry CLI x.x.x
```

---

## Quick Start

### Step 1: Clone and Navigate

```bash
git clone https://github.com/noundry/NoundryStarter.git
cd NoundryStarter
```

### Step 2: Set Up the Database

**Option A: Docker (Recommended)**
```bash
docker run -d \
  --name noundrystarter-db \
  -e POSTGRES_DB=noundrystarter \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres123 \
  -p 5432:5432 \
  postgres:16
```

**Option B: Existing PostgreSQL**
```sql
CREATE DATABASE noundrystarter;
```

### Step 3: Configure Environment

```bash
cd src/NoundryStarter.Web
cp .env.example .env
```

Edit `.env` with your database credentials:
```env
DATABASE_CONNECTION_STRING=Host=localhost;Port=5432;Database=noundrystarter;Username=postgres;Password=postgres123
```

### Step 4: Run the Application

```bash
dotnet run
```

### Step 5: Open in Browser

Navigate to **https://localhost:7100**

Login with demo credentials:
- **Email:** `admin@starter.noundry.app`
- **Password:** `Admin123!`

---

## Solution Structure

```
NoundryStarter/
│
├── NoundryStarter.sln              # Visual Studio solution file
├── global.json                      # .NET SDK version pin (10.0.x)
├── nuget.config                     # NuGet package sources (including Noundry feed)
├── noundry.json                     # Noundry Engine configuration
├── README.md                        # Project overview
├── SETUP.md                         # Installation guide
│
├── docs/                            # Documentation
│   ├── GETTING-STARTED.md          # This file
│   ├── ARCHITECTURE.md             # Technical architecture
│   ├── SOCIAL-LOGINS.md            # OAuth configuration
│   ├── ND-CLI-COMMANDS.md          # CLI reference
│   └── TROUBLESHOOTING.md          # Common issues
│
└── src/
    └── NoundryStarter.Web/          # Main web application
        │
        ├── NoundryStarter.Web.csproj # Project file with all dependencies
        ├── Program.cs                # Application entry point & configuration
        │
        ├── appsettings.json          # Base configuration
        ├── appsettings.Development.json # Dev-specific settings
        ├── .env.example              # Environment template
        │
        ├── Models/                   # Domain entities
        │   ├── User.cs              # User account entity
        │   ├── UserProfile.cs       # Extended user information
        │   ├── Customer.cs          # Business entity (CRM)
        │   └── Notification.cs      # User notifications
        │
        ├── Services/                 # Business logic layer
        │   ├── IUserService.cs      # User operations interface
        │   ├── UserService.cs       # User operations implementation
        │   ├── ICustomerService.cs  # Customer operations interface
        │   ├── CustomerService.cs   # Customer operations implementation
        │   ├── IEmailService.cs     # Email sending interface
        │   ├── EmailService.cs      # Email sending implementation
        │   └── DatabaseSeeder.cs    # Development data seeding
        │
        ├── Pages/                    # Razor Pages (UI)
        │   ├── _ViewImports.cshtml  # Global imports & tag helpers
        │   ├── _ViewStart.cshtml    # Default layout assignment
        │   ├── Index.cshtml(.cs)    # Home/Welcome page
        │   ├── Login.cshtml(.cs)    # Authentication
        │   ├── Register.cshtml(.cs) # Account creation
        │   ├── ForgotPassword.cshtml(.cs)
        │   ├── ResetPassword.cshtml(.cs)
        │   ├── Error.cshtml(.cs)    # Error handling
        │   │
        │   ├── Shared/              # Shared layouts
        │   │   ├── _Layout.cshtml   # Main app layout (sidebar)
        │   │   └── _AuthLayout.cshtml # Auth pages layout
        │   │
        │   ├── Dashboard/           # Dashboard feature
        │   │   └── Index.cshtml(.cs)
        │   │
        │   ├── Customers/           # Customer management
        │   │   ├── Index.cshtml(.cs) # List with CRUD modals
        │   │   ├── Details.cshtml(.cs) # Full page view
        │   │   └── index.js         # Alpine.js components
        │   │
        │   └── Settings/            # User settings
        │       ├── Index.cshtml(.cs) # App preferences
        │       └── Profile.cshtml(.cs) # User profile
        │
        ├── Styles/                   # CSS source files
        │   ├── app.css              # Tailwind entry point
        │   └── noundry-ui-safelist.html # Component class safelist
        │
        ├── wwwroot/                  # Static files (served directly)
        │   ├── css/app.css          # Compiled Tailwind CSS
        │   └── js/pages/            # Page-specific JavaScript
        │
        └── Properties/
            └── launchSettings.json  # IDE launch profiles
```

---

## Architecture Overview

### Layer Diagram

```
┌─────────────────────────────────────────────────────────────────────────┐
│                              PRESENTATION                                │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                      Razor Pages (.cshtml)                       │   │
│  │  • Index, Login, Register, Dashboard, Customers, Settings       │   │
│  │  • Uses Noundry.UI tag helpers for components                   │   │
│  │  • Alpine.js for client-side interactivity                      │   │
│  └─────────────────────────────────────────────────────────────────┘   │
│                                    │                                     │
│                                    ▼                                     │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                    Page Models (.cshtml.cs)                      │   │
│  │  • OnGet(), OnPost(), OnPostXxxAsync() handlers                 │   │
│  │  • [BindProperty] for form binding                              │   │
│  │  • Dependency injection of services                              │   │
│  └─────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                           BUSINESS LOGIC                                 │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                    Services (IXxxService)                        │   │
│  │  • UserService: Authentication, user management                  │   │
│  │  • CustomerService: CRUD operations, search                      │   │
│  │  • EmailService: Notification sending                            │   │
│  │  • Uses Noundry.Guardian for validation                          │   │
│  └─────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                            DATA ACCESS                                   │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                Noundry.Tuxedo (QueryBuilder)                     │   │
│  │  • Type-safe SQL query building                                  │   │
│  │  • LINQ-like syntax for filtering, sorting, paging               │   │
│  │  • Async operations with IDbConnection                           │   │
│  └─────────────────────────────────────────────────────────────────┘   │
│                                    │                                     │
│                                    ▼                                     │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                    Models (Entity Classes)                       │   │
│  │  • Bowtie attributes: [Table], [Column], [Index]                │   │
│  │  • Auto-migration on startup                                     │   │
│  │  • [Computed] properties for derived values                      │   │
│  └─────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                             DATABASE                                     │
│  ┌─────────────────────────────────────────────────────────────────┐   │
│  │                        PostgreSQL                                │   │
│  │  • Tables: users, user_profiles, customers, notifications       │   │
│  │  • Indexes auto-created from [Index] attributes                  │   │
│  │  • Connection via Npgsql + ExceptionTranslatingDbConnection     │   │
│  └─────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

### Request Flow

```
Browser Request
       │
       ▼
┌──────────────────┐
│   Kestrel Web    │  HTTPS on port 7100
│     Server       │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│    Middleware    │
│  Pipeline:       │
│  • HSTS          │  Security headers
│  • Rate Limiting │  100 req/min
│  • CORS          │  Cross-origin policy
│  • Anti-Forgery  │  CSRF protection
│  • Session       │  User state (30 min)
│  • Static Files  │  wwwroot/*
│  • Routing       │  URL → Page mapping
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│   Razor Page     │
│   PageModel      │
│  • OnGetAsync()  │  Handle GET
│  • OnPostAsync() │  Handle POST
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│    Service       │  Business logic
│  (injected via   │
│   constructor)   │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  QueryBuilder    │  SQL generation
│  (Tuxedo ORM)    │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│   PostgreSQL     │  Data persistence
└──────────────────┘
```

### Package Dependencies

```
Application Layer
├── Noundry.UI (1.49.0)              UI Components (buttons, tables, modals)
├── Noundry.TagHelpers (1.1.0)       Custom Razor tag helpers
├── Noundry.Authnz (1.1.0)           OAuth 2.0 (Google, GitHub, Microsoft)
├── Noundry.RazorHelpers (1.1.0)     Razor page utilities
└── Noundry.Tailbreeze (1.2.1)       Tailwind CSS v4 integration

Data Layer
├── Noundry.Tuxedo (2.0.0)           Lightweight ORM / QueryBuilder
├── Noundry.Tuxedo.Bowtie (0.2.4)    Schema migrations
├── Noundry.Tuxedo.Cufflink (0.1.0)  Database seeding (with Bogus)
├── Noundry.Tuxedo.Exceptions (0.5.0) Friendly database error messages
└── Npgsql (9.0.2)                   PostgreSQL driver

Infrastructure
├── Noundry.Guardian (1.0.0)         Guard clauses & validation
├── Noundry.DotEnvX (1.0.0)          Environment variable loading
├── Noundry.Sanquhar (1.0.0)         Email sending (SMTP)
├── BCrypt.Net-Next (4.0.3)          Password hashing
└── Serilog.AspNetCore (9.0.0)       Structured logging
```

---

## Using the ND CLI

The Noundry CLI (`nd`) accelerates development by scaffolding code.

### Install the CLI

```bash
# Install globally
dotnet tool install -g Noundry.Cli

# Update to latest
dotnet tool update -g Noundry.Cli

# Verify installation
nd --version
```

### CLI Command Reference

| Command | Description |
|---------|-------------|
| `nd init` | Initialize a new Noundry project |
| `nd new entity` | Generate a new entity/model |
| `nd new service` | Generate a service (interface + implementation) |
| `nd new page` | Generate a Razor page |
| `nd new crud` | Generate full CRUD pages for an entity |
| `nd new module` | Generate entity + service + CRUD pages |
| `nd dn build` | Build the solution |
| `nd dn run` | Run the application |
| `nd dn test` | Run tests |
| `nd db migrate` | Apply database migrations |
| `nd db seed` | Run database seeder |

---

## Scaffolding New Features

### Example: Adding a Product Entity

Let's walk through adding a complete "Products" feature to NoundryStarter.

#### Step 1: Generate the Entity

```bash
cd src/NoundryStarter.Web

# Generate a Product entity with fields
nd new entity Product --fields "Name:string,SKU:string,Price:decimal,StockQuantity:int,IsActive:bool,Description:string?,CategoryId:Guid?"
```

This creates `Models/Product.cs`:

```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Noundry.Tuxedo.Bowtie.Attributes;

namespace NoundryStarter.Web.Models;

[Table("products")]
public class Product
{
    [ExplicitKey]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("name", MaxLength = 255)]
    public string Name { get; set; } = string.Empty;

    [Column("sku", MaxLength = 50)]
    [Index("IX_Products_SKU", IsUnique = true)]
    public string SKU { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("stock_quantity")]
    [DefaultValue(0)]
    public int StockQuantity { get; set; }

    [Column("is_active")]
    [DefaultValue(true)]
    public bool IsActive { get; set; } = true;

    [Column("description")]
    public string? Description { get; set; }

    [Column("category_id")]
    public Guid? CategoryId { get; set; }

    [Column("created_at")]
    [DefaultValue("now()")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    [DefaultValue("now()")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
```

#### Step 2: Generate the Service

```bash
# Generate service with CRUD operations
nd new service ProductService --entity Product
```

This creates `Services/IProductService.cs`:

```csharp
using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public interface IProductService
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product?> GetBySKUAsync(string sku);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> SearchAsync(string? query, int page = 1, int pageSize = 25);
    Task<int> GetTotalCountAsync(string? query = null);
    Task<Product> CreateAsync(Product product);
    Task<Product> UpdateAsync(Product product);
    Task<bool> DeleteAsync(Guid id);
}
```

And `Services/ProductService.cs`:

```csharp
using System.Data;
using Noundry.Guardian;
using Noundry.Tuxedo;
using NoundryStarter.Web.Models;

namespace NoundryStarter.Web.Services;

public class ProductService : IProductService
{
    private readonly IDbConnection _connection;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IDbConnection connection, ILogger<ProductService> logger)
    {
        _connection = Guard.Against.Null(connection);
        _logger = Guard.Against.Null(logger);
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await new QueryBuilder<Product>()
            .SelectAll()
            .Where(p => p.Id == id)
            .SingleOrDefaultAsync(_connection);
    }

    public async Task<Product?> GetBySKUAsync(string sku)
    {
        return await new QueryBuilder<Product>()
            .SelectAll()
            .Where(p => p.SKU == sku)
            .SingleOrDefaultAsync(_connection);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await new QueryBuilder<Product>()
            .SelectAll()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(_connection);
    }

    public async Task<IEnumerable<Product>> SearchAsync(string? query, int page = 1, int pageSize = 25)
    {
        var builder = new QueryBuilder<Product>()
            .SelectAll()
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            builder = builder.And(p =>
                p.Name.Contains(query) ||
                p.SKU.Contains(query) ||
                p.Description!.Contains(query));
        }

        return await builder
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(_connection);
    }

    public async Task<int> GetTotalCountAsync(string? query = null)
    {
        var builder = new QueryBuilder<Product>()
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            builder = builder.And(p =>
                p.Name.Contains(query) ||
                p.SKU.Contains(query));
        }

        return await builder.CountAsync(_connection);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        Guard.Against.Null(product);
        Guard.Against.NullOrWhiteSpace(product.Name);
        Guard.Against.NullOrWhiteSpace(product.SKU);

        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;

        await new QueryBuilder<Product>()
            .Insert(product)
            .ExecuteAsync(_connection);

        _logger.LogInformation("Created product {ProductId}: {ProductName}", product.Id, product.Name);
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        Guard.Against.Null(product);
        product.UpdatedAt = DateTime.UtcNow;

        await new QueryBuilder<Product>()
            .Update(product)
            .Where(p => p.Id == product.Id)
            .ExecuteAsync(_connection);

        _logger.LogInformation("Updated product {ProductId}", product.Id);
        return product;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var result = await new QueryBuilder<Product>()
            .Delete()
            .Where(p => p.Id == id)
            .ExecuteAsync(_connection);

        if (result > 0)
        {
            _logger.LogInformation("Deleted product {ProductId}", id);
            return true;
        }

        return false;
    }
}
```

#### Step 3: Register the Service

Add to `Program.cs` in the services section:

```csharp
// Application Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();  // Add this line
builder.Services.AddScoped<IEmailService, EmailService>();
```

#### Step 4: Generate CRUD Pages

```bash
# Generate full CRUD pages
nd new crud Products --entity Product
```

This creates:

```
Pages/
└── Products/
    ├── Index.cshtml          # List view with data table
    ├── Index.cshtml.cs       # Page model with handlers
    ├── Details.cshtml        # Single item view
    ├── Details.cshtml.cs
    └── index.js              # Alpine.js components
```

#### Step 5: Add Navigation Link

Edit `Pages/Shared/_Layout.cshtml` to add a sidebar link:

```html
<!-- Add after Customers link -->
<a asp-page="/Products/Index"
   class="flex items-center gap-3 px-4 py-2.5 text-sm font-medium rounded-xl transition-all duration-200
          @(currentPage.StartsWith("/Products") ? "bg-white/20 text-white" : "text-indigo-100 hover:bg-white/10 hover:text-white")">
    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4"/>
    </svg>
    Products
</a>
```

#### Step 6: Run and Test

```bash
# Build and run
nd dn run

# Or with the standard .NET CLI
dotnet run
```

Navigate to **https://localhost:7100/Products** to see your new feature!

---

### Example: Adding a Single Page

```bash
# Generate a simple page
nd new page Reports/Monthly

# Generate a page with a specific layout
nd new page Reports/Monthly --layout _Layout
```

This creates:

`Pages/Reports/Monthly.cshtml`:
```html
@page
@model MonthlyModel
@{
    ViewData["Title"] = "Monthly Report";
}

<div class="space-y-6">
    <div>
        <h2 class="text-2xl font-bold text-slate-900">Monthly Report</h2>
        <p class="text-slate-500">Your page description here</p>
    </div>

    <!-- Add your content here -->
</div>
```

`Pages/Reports/Monthly.cshtml.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NoundryStarter.Web.Pages.Reports;

public class MonthlyModel : PageModel
{
    public IActionResult OnGet()
    {
        // Require authentication
        if (HttpContext.Session.GetString("UserId") == null)
        {
            return RedirectToPage("/Login");
        }

        return Page();
    }
}
```

---

### Example: Adding a Complete Module

For a complete feature with entity, service, and pages:

```bash
# Generate everything at once
nd new module Invoices --fields "Number:string,CustomerId:Guid,Amount:decimal,Status:string,DueDate:DateTime,PaidAt:DateTime?"
```

This generates:
- `Models/Invoice.cs` - Entity with Bowtie attributes
- `Services/IInvoiceService.cs` - Service interface
- `Services/InvoiceService.cs` - Service implementation
- `Pages/Invoices/Index.cshtml(.cs)` - List page with CRUD
- `Pages/Invoices/Details.cshtml(.cs)` - Detail page
- `Pages/Invoices/index.js` - Alpine.js components

---

## Understanding the Code

### Entity Attributes Explained

```csharp
[Table("products")]                    // Maps to database table "products"
public class Product
{
    [ExplicitKey]                      // Primary key (not auto-increment)
    [Column("id")]                     // Column name in database
    public Guid Id { get; set; }

    [Column("name", MaxLength = 255)]  // VARCHAR(255)
    public string Name { get; set; }

    [Column("sku", MaxLength = 50)]
    [Index("IX_Products_SKU", IsUnique = true)]  // Unique index
    public string SKU { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("is_active")]
    [DefaultValue(true)]               // Default value in database
    public bool IsActive { get; set; }

    [Column("created_at")]
    [DefaultValue("now()")]            // PostgreSQL function for current timestamp
    public DateTime CreatedAt { get; set; }

    [Computed]                         // Not stored, calculated on read
    public string DisplayName => $"{Name} ({SKU})";
}
```

### QueryBuilder Patterns

```csharp
// Simple select
var product = await new QueryBuilder<Product>()
    .SelectAll()
    .Where(p => p.Id == id)
    .SingleOrDefaultAsync(_connection);

// Select with multiple conditions
var products = await new QueryBuilder<Product>()
    .SelectAll()
    .Where(p => p.IsActive)
    .And(p => p.Price > 100)
    .And(p => p.StockQuantity > 0)
    .OrderBy(p => p.Name)
    .ToListAsync(_connection);

// Search with pagination
var results = await new QueryBuilder<Product>()
    .SelectAll()
    .Where(p => p.Name.Contains(searchTerm))
    .OrderByDescending(p => p.CreatedAt)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToListAsync(_connection);

// Count
var count = await new QueryBuilder<Product>()
    .Where(p => p.IsActive)
    .CountAsync(_connection);

// Insert
await new QueryBuilder<Product>()
    .Insert(newProduct)
    .ExecuteAsync(_connection);

// Update
await new QueryBuilder<Product>()
    .Update(product)
    .Where(p => p.Id == product.Id)
    .ExecuteAsync(_connection);

// Delete
await new QueryBuilder<Product>()
    .Delete()
    .Where(p => p.Id == id)
    .ExecuteAsync(_connection);
```

### Page Model Patterns

```csharp
public class ProductsModel : PageModel
{
    private readonly IProductService _productService;

    // Constructor injection
    public ProductsModel(IProductService productService)
    {
        _productService = productService;
    }

    // Properties for the view
    public IEnumerable<Product> Products { get; set; } = [];

    // Bound properties for forms
    [BindProperty]
    public Product NewProduct { get; set; } = new();

    [BindProperty]
    public Product EditProduct { get; set; } = new();

    // GET handler
    public async Task<IActionResult> OnGetAsync()
    {
        // Auth check
        if (HttpContext.Session.GetString("UserId") == null)
            return RedirectToPage("/Login");

        Products = await _productService.GetAllAsync();
        return Page();
    }

    // POST handler for create
    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            Products = await _productService.GetAllAsync();
            return Page();
        }

        await _productService.CreateAsync(NewProduct);
        TempData["Success"] = "Product created successfully!";
        return RedirectToPage();
    }

    // POST handler for delete (with parameter)
    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _productService.DeleteAsync(id);
        TempData["Success"] = "Product deleted successfully!";
        return RedirectToPage();
    }
}
```

---

## Next Steps

### Recommended Learning Path

1. **Explore the existing code**
   - Read through `CustomerService.cs` to understand the QueryBuilder
   - Examine `Pages/Customers/Index.cshtml` for UI patterns
   - Study `Program.cs` for configuration patterns

2. **Add a simple entity**
   - Use `nd new entity` to create a Category model
   - Implement a basic CategoryService
   - Create a simple list page

3. **Build a complete feature**
   - Use `nd new module` to scaffold a full feature
   - Customize the generated code
   - Add relationships between entities

4. **Configure OAuth**
   - Follow [SOCIAL-LOGINS.md](SOCIAL-LOGINS.md) to set up GitHub login
   - Test the OAuth flow

5. **Deploy your application**
   - Review [SETUP.md](../SETUP.md) for production configuration
   - Set up environment variables
   - Deploy to your hosting platform

### Additional Resources

- [Architecture Deep Dive](ARCHITECTURE.md)
- [ND CLI Reference](ND-CLI-COMMANDS.md)
- [Troubleshooting Guide](TROUBLESHOOTING.md)
- [Noundry Documentation](https://docs.noundry.dev)

---

## Quick Reference Card

### Common ND CLI Commands

```bash
# Create new entity
nd new entity [Name] --fields "[Field:Type,...]"

# Create new service
nd new service [Name]Service --entity [EntityName]

# Create new page
nd new page [Folder]/[PageName]

# Create full CRUD
nd new crud [PluralName] --entity [EntityName]

# Create complete module
nd new module [Name] --fields "[Field:Type,...]"

# Build & Run
nd dn build
nd dn run

# Database
nd db migrate
nd db seed
```

### Entity Field Types

| Type | C# Type | PostgreSQL |
|------|---------|------------|
| `string` | `string` | `VARCHAR` |
| `string?` | `string?` | `VARCHAR NULL` |
| `int` | `int` | `INTEGER` |
| `long` | `long` | `BIGINT` |
| `decimal` | `decimal` | `DECIMAL` |
| `bool` | `bool` | `BOOLEAN` |
| `DateTime` | `DateTime` | `TIMESTAMP` |
| `Guid` | `Guid` | `UUID` |
| `Guid?` | `Guid?` | `UUID NULL` |

### Project Ports

| Environment | HTTPS | HTTP |
|-------------|-------|------|
| Development | 7100 | 5100 |

### Demo Accounts

| Email | Password | Role |
|-------|----------|------|
| admin@starter.noundry.app | Admin123! | Admin |
| user@starter.noundry.app | User123! | User |
