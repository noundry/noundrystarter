# NoundryStarter

A turn-key business application template built with the Noundry platform. This template provides everything you need to start building modern web applications with ASP.NET Core Razor Pages.

---

## How to Run (5 Minutes)

```bash
# 1. Clone the repository
git clone https://github.com/noundry/NoundryStarter.git
cd NoundryStarter

# 2. Start PostgreSQL (Docker)
docker run -d --name noundrystarter-db \
  -e POSTGRES_DB=noundrystarter \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres123 \
  -p 5432:5432 postgres:16

# 3. Configure environment
cd src/NoundryStarter.Web
cp .env.example .env
# Edit .env: DATABASE_CONNECTION_STRING=Host=localhost;Port=5432;Database=noundrystarter;Username=postgres;Password=postgres123

# 4. Run the application
dotnet run

# 5. Open browser
# https://localhost:7100
```

### Demo Login Credentials

| Email | Password | Role |
|-------|----------|------|
| **admin@starter.noundry.app** | **Admin123!** | Admin |
| **user@starter.noundry.app** | **User123!** | User |

---

## Deploy to Production (Noundry Engine)

Deploy your application to a live URL in minutes using Noundry Engine CLI (`ndng`).

### Prerequisites

- Ubuntu 22.04+ server with SSH access
- [Noundry Engine CLI](https://www.nuget.org/packages/Noundry.Engine.Cli) installed

```bash
dotnet tool install --global Noundry.Engine.Cli
```

### One-Command Deployment

```bash
# From the project directory
ndng up myapp --cloud aws --source ./src/NoundryStarter.Web

# Your app is live at: https://myapp.noundry.app
```

### Step-by-Step Deployment

```bash
# 1. Initialize your server (installs Docker, Nginx, SSL)
ndng init \
  --host YOUR_SERVER_IP \
  --key ~/.ssh/id_rsa \
  --email your@email.com \
  --engine-api-key YOUR_ENGINE_KEY

# 2. Add your test domain (free *.noundry.app SSL)
ndng add myapp --test --port 5000

# 3. Set up PostgreSQL database
ndng database --type postgres --name noundrystarter --user noundrystarter_user
# Save the generated password!

# 4. Update .env.production with database password
cd src/NoundryStarter.Web
# Edit .env.production with your connection string

# 5. Sync environment variables to server
ndng env sync myapp.noundry.app --env-file .env.production

# 6. Build and deploy
dotnet publish -c Release -o ./publish
ndng deploy myapp.noundry.app --source ./publish

# Your app is live at: https://myapp.noundry.app
```

### Custom Domain Deployment

```bash
# Point your domain DNS to your server IP first
ndng add myapp.com --port 5000 --ssl
ndng deploy myapp.com --source ./publish
```

### Useful Commands

```bash
ndng list                    # View all deployments
ndng log myapp-noundry-app   # Stream application logs
ndng cache                   # Install Redis cache
ndng queue                   # Install RabbitMQ
```

---

## Features

- **Dashboard** - Overview with statistics and quick actions
- **Customer Management** - Full CRUD with search, pagination, and modals
- **Authentication** - Login, Register, Forgot Password, Reset Password
- **OAuth Integration** - Google, GitHub, and Microsoft social logins
- **User Profiles** - Profile management and password changes
- **Settings** - Application preferences and notifications
- **Modern UI** - Beautiful components with Tailwind CSS v4

## Included Noundry Packages

| Package | Description |
|---------|-------------|
| Noundry.Guardian | Guard clauses and validation |
| Noundry.DotEnvX | Environment variable loading |
| Noundry.Tuxedo | Lightweight ORM |
| Noundry.Tuxedo.Bowtie | Schema migrations |
| Noundry.Tuxedo.Cufflink | Database seeding |
| Noundry.Tuxedo.Exceptions | Friendly error messages |
| Noundry.UI | Pre-built UI components |
| Noundry.TagHelpers | Razor tag helpers |
| Noundry.Authnz | OAuth 2.0 authentication |
| Noundry.RazorHelpers | Razor page utilities |
| Noundry.Tailbreeze | Tailwind CSS v4 integration |
| Noundry.Sanquhar | Email sending |

## Quick Start

1. **Clone the template**
   ```bash
   git clone https://github.com/noundry/NoundryStarter.git
   cd NoundryStarter
   ```

2. **Configure environment**
   ```bash
   cp src/NoundryStarter.Web/.env.example src/NoundryStarter.Web/.env
   # Edit .env with your database connection string
   ```

3. **Create PostgreSQL database**
   ```bash
   # Using Docker
   docker run -d --name noundrystarter-db \
     -e POSTGRES_DB=noundrystarter \
     -e POSTGRES_USER=postgres \
     -e POSTGRES_PASSWORD=your_password \
     -p 5432:5432 \
     postgres:16
   ```

4. **Run the application**
   ```bash
   cd src/NoundryStarter.Web
   dotnet run
   ```

5. **Open in browser**
   - Navigate to https://localhost:7100
   - Login with demo account: `admin@starter.noundry.app` / `Admin123!`

## Project Structure

```
NoundryStarter/
├── src/
│   └── NoundryStarter.Web/
│       ├── Models/          # Entity models (User, Customer, etc.)
│       ├── Services/        # Business logic services
│       ├── Pages/           # Razor Pages
│       │   ├── Dashboard/   # Dashboard page
│       │   ├── Customers/   # Customer management
│       │   ├── Settings/    # App settings & profile
│       │   └── Shared/      # Layouts
│       ├── Styles/          # Tailwind CSS
│       └── wwwroot/         # Static files
├── docs/                    # Documentation
└── README.md
```

## Demo Accounts

| Email | Password | Role |
|-------|----------|------|
| admin@starter.noundry.app | Admin123! | Admin |
| user@starter.noundry.app | User123! | User |

## Documentation

- [Setup Guide](SETUP.md) - Detailed installation instructions
- [UI Guidelines](docs/UI-GUIDELINES.md) - **Required** Noundry.UI component usage
- [Social Logins](docs/SOCIAL-LOGINS.md) - OAuth provider configuration
- [ND CLI Commands](docs/ND-CLI-COMMANDS.md) - Noundry CLI reference
- [Troubleshooting](docs/TROUBLESHOOTING.md) - Common issues and solutions
- [Architecture](docs/ARCHITECTURE.md) - Solution structure and patterns

## Tech Stack

- .NET 10.0
- ASP.NET Core Razor Pages
- PostgreSQL
- Tailwind CSS v4
- Alpine.js

## License

MIT License - See [LICENSE](LICENSE) for details.
