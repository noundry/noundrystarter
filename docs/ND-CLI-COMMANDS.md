# ND CLI Commands Reference

The Noundry CLI (`nd`) provides commands for managing Noundry projects, packages, and code generation.

## Installation

```bash
# Install globally
dotnet tool install -g Noundry.Cli

# Verify installation
nd --version
```

## Project Commands

### Initialize a New Project

```bash
# Create a new Noundry project
nd init MyProject

# Create with specific template
nd init MyProject --template webapp

# Create in current directory
nd init . --template webapp
```

### Install Packages

```bash
# Install all Noundry packages
nd install

# Install specific package
nd install Noundry.UI

# Install with specific version
nd install Noundry.UI@1.49.0
```

### Update Packages

```bash
# Update all Noundry packages to latest
nd update

# Update specific package
nd update Noundry.UI

# Check for available updates
nd update --check
```

## Code Generation

### Generate a New Entity/Model

```bash
# Generate a model with Bowtie attributes
nd new entity Product

# Generate with specific fields
nd new entity Product --fields "Name:string,Price:decimal,IsActive:bool"
```

### Generate a Service

```bash
# Generate interface and implementation
nd new service ProductService

# Generate for existing entity
nd new service ProductService --entity Product
```

### Generate a Razor Page

```bash
# Generate a new page
nd new page Products/Index

# Generate CRUD pages for an entity
nd new crud Products --entity Product
```

### Generate a Module

```bash
# Generate a complete module (entity, service, pages)
nd new module Products
```

## .NET Commands (Shortcuts)

The `nd dn` prefix provides shortcuts for common .NET commands:

```bash
# Build the solution
nd dn build

# Run the project
nd dn run

# Run tests
nd dn test

# Clean build outputs
nd dn clean

# Restore packages
nd dn restore
```

## Database Commands

### Run Migrations

```bash
# Apply pending migrations
nd db migrate

# Create a new migration
nd db migration add AddProductTable

# Rollback last migration
nd db migrate --rollback
```

### Database Seeding

```bash
# Run database seeder
nd db seed

# Seed with specific data file
nd db seed --file seeds/products.json
```

## Deployment Commands

### NDNG (Noundry Next Gen) Deployment

```bash
# Login to Noundry Cloud
ndng login

# Deploy to staging
ndng deploy --env staging

# Deploy to production
ndng deploy --env production

# View deployment status
ndng status

# View logs
ndng logs --env staging
```

## Configuration

### View Current Configuration

```bash
# Show project configuration
nd config show

# Show specific setting
nd config get packageSource
```

### Set Configuration

```bash
# Set a configuration value
nd config set packageSource "https://api.noundry.dev/nuget/v3/index.json"
```

## Utility Commands

### Health Check

```bash
# Check project health and dependencies
nd health

# Check with verbose output
nd health --verbose
```

### Clean

```bash
# Clean generated files
nd clean

# Clean including node_modules
nd clean --all
```

### Info

```bash
# Show project info
nd info

# Show installed Noundry packages
nd info --packages
```

## Common Workflows

### Starting a New Feature

```bash
# 1. Generate the entity
nd new entity Invoice --fields "Number:string,Amount:decimal,Status:string,CustomerId:Guid"

# 2. Generate the service
nd new service InvoiceService --entity Invoice

# 3. Generate CRUD pages
nd new crud Invoices --entity Invoice

# 4. Run the app to apply migrations
nd dn run
```

### Updating All Packages

```bash
# Check for updates first
nd update --check

# Apply updates
nd update

# Rebuild and test
nd dn build && nd dn test
```

### Deploying to Production

```bash
# 1. Build for release
nd dn build -c Release

# 2. Run tests
nd dn test

# 3. Deploy
ndng deploy --env production
```

## Environment Variables

| Variable | Description |
|----------|-------------|
| `ND_CONFIG_PATH` | Custom config file path |
| `ND_PACKAGE_SOURCE` | Override NuGet source |
| `ND_VERBOSE` | Enable verbose output |

## Getting Help

```bash
# General help
nd --help

# Command-specific help
nd new --help
nd db --help
ndng deploy --help
```

## Troubleshooting

### "nd: command not found"

Ensure the .NET tools path is in your PATH:
```bash
export PATH="$PATH:$HOME/.dotnet/tools"
```

### Package Restore Fails

Check your `nuget.config` includes the Noundry source:
```xml
<add key="Noundry" value="https://api.noundry.dev/nuget/v3/index.json" />
```

### Migration Errors

1. Ensure database connection string is correct
2. Check PostgreSQL is running
3. Run `nd db migrate --verbose` for detailed errors
