# NoundryStarter Setup Guide

This guide walks you through setting up NoundryStarter from scratch.

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [PostgreSQL 14+](https://www.postgresql.org/download/) (or Docker)
- [Node.js 18+](https://nodejs.org/) (for Tailwind CSS processing)
- IDE: [Rider](https://www.jetbrains.com/rider/), [VS Code](https://code.visualstudio.com/), or [Visual Studio 2022](https://visualstudio.microsoft.com/)

## Database Setup

### Option 1: Docker (Recommended)

```bash
# Create and start PostgreSQL container
docker run -d \
  --name noundrystarter-db \
  -e POSTGRES_DB=noundrystarter \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=your_secure_password \
  -p 5432:5432 \
  postgres:16

# Verify it's running
docker ps
```

### Option 2: Manual PostgreSQL Installation

1. Install PostgreSQL from the official website
2. Create a new database:
   ```sql
   CREATE DATABASE noundrystarter;
   ```

## Environment Configuration

1. Copy the example environment file:
   ```bash
   cd src/NoundryStarter.Web
   cp .env.example .env
   ```

2. Edit `.env` with your settings:
   ```env
   # Required: Database connection
   DATABASE_CONNECTION_STRING=Host=localhost;Port=5432;Database=noundrystarter;Username=postgres;Password=your_password

   # Optional: OAuth providers (see docs/SOCIAL-LOGINS.md)
   GOOGLE_CLIENT_ID=
   GOOGLE_CLIENT_SECRET=
   GITHUB_CLIENT_ID=
   GITHUB_CLIENT_SECRET=
   ```

## Running the Application

### Development Mode

```bash
cd src/NoundryStarter.Web

# Restore packages
dotnet restore

# Run the application
dotnet run
```

The application will:
1. Load environment variables from `.env`
2. Run database migrations automatically (Bowtie)
3. Seed demo data in development mode
4. Start the web server at https://localhost:7100

### Hot Reload (Recommended for Development)

For the best development experience with hot reload:

```bash
# In your IDE (Rider/VS), simply press F5 or Debug
# RuntimeCompilation is enabled in development mode
```

Or using `dotnet watch`:
```bash
dotnet watch run
```

**Note:** The debugger and hot reload work together when using RuntimeCompilation.

## IDE Configuration

### JetBrains Rider

1. Open `NoundryStarter.sln`
2. Set `NoundryStarter.Web` as the startup project
3. Use the "https" launch profile
4. Press F5 to debug with hot reload

### Visual Studio Code

1. Open the root folder
2. Install the C# Dev Kit extension
3. Run > Start Debugging (F5)

### Visual Studio 2022

1. Open `NoundryStarter.sln`
2. Set startup project to `NoundryStarter.Web`
3. Press F5 to run

## First Run

1. Navigate to https://localhost:7100
2. You'll see the welcome page with options to sign in or create an account
3. Use the demo admin account:
   - Email: `admin@starter.noundry.app`
   - Password: `Admin123!`
4. Explore the Dashboard, Customers, and Settings

## Build and Publish

### Development Build

```bash
dotnet build
```

### Production Build

```bash
dotnet publish -c Release -o ./publish
```

### Docker Build

```dockerfile
# Example Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/NoundryStarter.Web/NoundryStarter.Web.csproj", "NoundryStarter.Web/"]
RUN dotnet restore "NoundryStarter.Web/NoundryStarter.Web.csproj"
COPY . .
RUN dotnet publish "src/NoundryStarter.Web/NoundryStarter.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NoundryStarter.Web.dll"]
```

## Noundry Package Sources

The NuGet packages are restored from the Noundry package source configured in `nuget.config`:

```xml
<packageSources>
  <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  <add key="noundry" value="https://packages.noundry.com/v3/index.json" />
</packageSources>
```

## Next Steps

- [Configure Social Logins](docs/SOCIAL-LOGINS.md)
- [Learn ND CLI Commands](docs/ND-CLI-COMMANDS.md)
- [Understand the Architecture](docs/ARCHITECTURE.md)
