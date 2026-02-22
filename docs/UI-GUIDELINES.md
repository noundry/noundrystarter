# UI Guidelines

This document defines the mandatory UI patterns for NoundryStarter applications.

## CRITICAL: Always Use Noundry.UI Components

**You MUST use Noundry.UI TagHelpers for all UI elements where a component exists.**

Do NOT hand-roll HTML/Tailwind for elements that have Noundry.UI equivalents. This ensures consistency, accessibility, and maintainability across all Noundry applications.

---

## Required Component Mappings

### Form Controls

| Instead of... | Use... |
|---------------|--------|
| `<button class="bg-indigo-600 text-white...">` | `<noundry-button variant="primary">` |
| `<input type="text" class="border...">` | `<noundry-text-input asp-for="Property">` |
| `<input type="email" class="...">` | `<noundry-text-input type="email" asp-for="Property">` |
| `<input type="password" class="...">` | `<noundry-text-input type="password" asp-for="Property">` |
| `<textarea class="...">` | `<noundry-textarea asp-for="Property">` |
| `<select class="...">` | `<noundry-select asp-for="Property">` |
| `<input type="checkbox" class="...">` | `<noundry-checkbox asp-for="Property">` |
| Toggle switches | `<noundry-switch asp-for="Property">` |
| Date pickers | `<noundry-date-picker asp-for="Property">` |
| Range sliders | `<noundry-range-slider asp-for="Property">` |

### Data Display

| Instead of... | Use... |
|---------------|--------|
| `<table class="...">` | `<noundry-table>` with child components |
| `<div class="card...">` | `<noundry-card>` with `<noundry-card-header>`, `<noundry-card-body>`, `<noundry-card-footer>` |
| Hand-rolled stat boxes | `<noundry-stat-card label="..." value="..." icon="...">` |
| `<span class="badge...">` | `<noundry-badge variant="success">` |
| Copy buttons | `<noundry-copy-to-clipboard text="...">` |
| Pagination | `<noundry-pagination current-page="..." total-pages="...">` |

### Feedback & Status

| Instead of... | Use... |
|---------------|--------|
| `<div class="alert...">` | `<noundry-alert type="error|success|warning|info">` |
| `<div class="toast...">` | `<noundry-toast>` with `<noundry-toast-container>` |
| Loading spinners | `<noundry-spinner>` |
| Skeleton loaders | `<noundry-skeleton>` |
| Progress bars | `<noundry-progress value="..." max="...">` |

### Navigation & Layout

| Instead of... | Use... |
|---------------|--------|
| Breadcrumb navigation | `<noundry-breadcrumbs>` with `<noundry-breadcrumb-item>` |
| Tab interfaces | `<noundry-tabs>` with `<noundry-tab-item>` |
| Accordion/collapsible | `<noundry-accordion>` with `<noundry-accordion-item>` |
| Dropdown menus | `<noundry-dropdown-menu>` with `<noundry-dropdown-item>` |

### Overlays & Modals

| Instead of... | Use... |
|---------------|--------|
| Modal dialogs | `<noundry-modal>` |
| Side panels | `<noundry-slide-over>` |
| Tooltips | `<noundry-tooltip text="...">` |
| Popovers | `<noundry-popover>` |

---

## Examples

### Correct Usage

```html
<!-- Dashboard stats -->
<div class="grid grid-cols-4 gap-6">
    <noundry-stat-card label="Total Users" value="@Model.UserCount" icon="users" variant="primary" />
    <noundry-stat-card label="Revenue" value="$@Model.Revenue" icon="revenue" variant="success" />
</div>

<!-- Data table -->
<noundry-card>
    <noundry-card-header>
        <h2>Customers</h2>
    </noundry-card-header>
    <noundry-table striped="true" hoverable="true">
        <noundry-table-head>
            <noundry-table-row>
                <noundry-table-header>Name</noundry-table-header>
                <noundry-table-header>Email</noundry-table-header>
                <noundry-table-header>Status</noundry-table-header>
            </noundry-table-row>
        </noundry-table-head>
        <noundry-table-body>
            @foreach (var customer in Model.Customers)
            {
                <noundry-table-row>
                    <noundry-table-cell>@customer.Name</noundry-table-cell>
                    <noundry-table-cell>@customer.Email</noundry-table-cell>
                    <noundry-table-cell>
                        <noundry-badge variant="success">Active</noundry-badge>
                    </noundry-table-cell>
                </noundry-table-row>
            }
        </noundry-table-body>
    </noundry-table>
</noundry-card>

<!-- Form -->
<form method="post">
    <noundry-text-input asp-for="Email" label="Email" type="email" required="true" />
    <noundry-text-input asp-for="Password" label="Password" type="password" required="true" />
    <noundry-button type="submit" variant="primary">Sign In</noundry-button>
</form>

<!-- Alerts -->
@if (Model.SuccessMessage != null)
{
    <noundry-alert type="success" dismissible="true">@Model.SuccessMessage</noundry-alert>
}
```

### Incorrect Usage (DO NOT DO THIS)

```html
<!-- WRONG: Hand-rolled button -->
<button class="bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700">
    Save
</button>

<!-- WRONG: Hand-rolled input -->
<input type="text" class="w-full px-4 py-2 border border-gray-300 rounded-lg" />

<!-- WRONG: Hand-rolled table -->
<table class="w-full">
    <thead class="bg-gray-50">
        <tr>
            <th class="text-left py-3 px-4">Name</th>
        </tr>
    </thead>
</table>

<!-- WRONG: Hand-rolled alert -->
<div class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg">
    Error message
</div>

<!-- WRONG: Hand-rolled stat card -->
<div class="bg-white rounded-xl shadow p-6">
    <p class="text-gray-500 text-sm">Total Users</p>
    <p class="text-3xl font-bold">1,234</p>
</div>
```

---

## When Raw HTML/Tailwind IS Acceptable

Raw HTML with Tailwind classes is acceptable for:

1. **Layout containers**: Grids, flexbox wrappers, spacing
   ```html
   <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
   ```

2. **Semantic sections**: Headers, footers, articles
   ```html
   <section class="py-12">
   ```

3. **Typography**: Headings, paragraphs, text styling
   ```html
   <h1 class="text-2xl font-bold text-gray-900">Page Title</h1>
   ```

4. **SVG icons**: Within component children
   ```html
   <noundry-button>
       <svg class="w-5 h-5 mr-2">...</svg>
       Save
   </noundry-button>
   ```

5. **Custom decorative elements**: Backgrounds, patterns, gradients
   ```html
   <div class="absolute inset-0 bg-gradient-to-r from-indigo-500 to-purple-600">
   ```

---

## Component Reference

For full component documentation, see the [Noundry.UI LLM Guide](../../LLM/Noundry.UI/LLM.md).

### Available Components (71 total)

**Form Controls**: `noundry-button`, `noundry-text-input`, `noundry-textarea`, `noundry-select`, `noundry-checkbox`, `noundry-switch`, `noundry-radio-group`, `noundry-date-picker`, `noundry-range-slider`, `noundry-combobox`, `noundry-multi-select`

**Data Display**: `noundry-table`, `noundry-card`, `noundry-stat-card`, `noundry-badge`, `noundry-copy-to-clipboard`, `noundry-pagination`, `noundry-skeleton`

**Feedback**: `noundry-alert`, `noundry-toast`, `noundry-progress`, `noundry-spinner`, `noundry-banner`

**Navigation**: `noundry-breadcrumbs`, `noundry-tabs`, `noundry-accordion`, `noundry-dropdown-menu`, `noundry-navigation-menu`, `noundry-command`

**Overlays**: `noundry-modal`, `noundry-slide-over`, `noundry-tooltip`, `noundry-popover`, `noundry-hover-card`, `noundry-context-menu`

---

## Setup Requirements

Ensure `_ViewImports.cshtml` includes:

```cshtml
@addTagHelper *, Noundry.UI
```

Ensure layouts include Alpine.js:

```html
<script defer src="https://cdn.jsdelivr.net/npm/alpinejs@3.x.x/dist/cdn.min.js"></script>
```
