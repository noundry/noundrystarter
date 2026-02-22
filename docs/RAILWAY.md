# Deploy to Railway

This guide covers deploying NoundryStarter to [Railway](https://railway.com) for production hosting.

> NoundryStarter supports both **Noundry Engine** (dev/preview) and **Railway** (production cloud) deployments. See `README.md` for Noundry Engine deployment.

---

## One-Click Deploy

<!-- Replace YOUR_TEMPLATE_CODE with your actual Railway template code after creating the template -->

[![Deploy on Railway](https://railway.com/button.svg)](https://railway.com/new/template/YOUR_TEMPLATE_CODE)

This deploys a complete stack:
- **NoundryStarter** web application
- **PostgreSQL** database with persistent volume
- Automatic SSL certificate and public domain
- Pre-configured health checks and restart policy

---

## CLI Deployment

### Prerequisites

- [Railway CLI](https://docs.railway.com/guides/cli) installed
- Railway account (Hobby plan or higher)

```bash
# Install Railway CLI
npm install -g @railway/cli

# Login
railway login
```

### Step 1: Create Project

```bash
cd src/NoundryStarter.Web

# Create a new Railway project
railway init -n "noundry-starter"
```

### Step 2: Add PostgreSQL

```bash
railway add -d postgres
```

Railway creates a PostgreSQL service with a persistent volume and exposes `DATABASE_URL` automatically.

### Step 3: Link Your App Service

```bash
railway service
# Select your app service (not the Postgres service)
```

### Step 4: Configure Variables

```bash
# Wire the database connection (uses Railway private networking)
railway variables --set "DATABASE_CONNECTION_STRING=\${{Postgres.DATABASE_URL}}"

# Required
railway variables --set "ASPNETCORE_ENVIRONMENT=Production"
railway variables --set "FORCE_MIGRATIONS=true"

# OAuth providers (optional - leave empty to skip)
railway variables --set "GOOGLE_CLIENT_ID="
railway variables --set "GOOGLE_CLIENT_SECRET="
railway variables --set "GITHUB_CLIENT_ID="
railway variables --set "GITHUB_CLIENT_SECRET="

# SMTP for email (optional)
railway variables --set "SMTP_HOST="
railway variables --set "SMTP_PORT=587"
railway variables --set "SMTP_USERNAME="
railway variables --set "SMTP_PASSWORD="
```

**Note:** `${{Postgres.DATABASE_URL}}` is Railway's reference variable syntax. Railway resolves it to the actual PostgreSQL connection string at runtime. The `DatabaseUrlParser` in Program.cs converts the `postgresql://` URL format into Npgsql's `Host=...;Port=...` format automatically.

### Step 5: Deploy

```bash
railway up
```

### Step 6: Generate Public Domain

```bash
railway domain
```

### Step 7: Set APP_URL

```bash
# Replace with your generated domain
railway variables --set "APP_URL=https://your-app.up.railway.app"
```

### Step 8: Verify

```bash
# Follow logs
railway logs -f

# Open in browser
railway open
```

---

## GitHub Integration

For automatic deployments on push:

1. Push your code to GitHub
2. In Railway dashboard, connect your service to the GitHub repo
3. Set **Root Directory** to `src/NoundryStarter.Web`
4. Set **Config File Path** to `src/NoundryStarter.Web/railway.json`
5. Enable **Wait for CI** if you have GitHub Actions running tests

Every push to your main branch triggers a new deployment with zero-downtime health check transitions.

### PR Preview Environments

Railway can create ephemeral environments for pull requests:

1. In Railway dashboard, go to **Project Settings > Environments**
2. Enable **PR Environments**
3. Each PR gets its own database, domain, and services

The `railway.json` configures PR environments to sleep when idle to reduce cost.

---

## Template Setup (For Template Creators)

To create the Railway template for NoundryStarter:

1. Deploy the project to Railway using the CLI steps above
2. Go to **Project Settings > Generate Template**
3. In the Template Composer, configure variables:

| Service | Variable | Default | Optional |
|---------|----------|---------|----------|
| web | `ASPNETCORE_ENVIRONMENT` | `Production` | No |
| web | `FORCE_MIGRATIONS` | `true` | No |
| web | `DATABASE_CONNECTION_STRING` | `${{Postgres.DATABASE_URL}}` | No |
| web | `APP_URL` | `https://${{RAILWAY_PUBLIC_DOMAIN}}` | No |
| web | `GOOGLE_CLIENT_ID` | | Yes |
| web | `GOOGLE_CLIENT_SECRET` | | Yes |
| web | `GITHUB_CLIENT_ID` | | Yes |
| web | `GITHUB_CLIENT_SECRET` | | Yes |
| web | `SMTP_HOST` | | Yes |
| web | `SMTP_PORT` | `587` | Yes |
| web | `SMTP_USERNAME` | | Yes |
| web | `SMTP_PASSWORD` | | Yes |
| Postgres | `POSTGRES_USER` | `railway` | No |
| Postgres | `POSTGRES_PASSWORD` | `${{secret(32)}}` | No |
| Postgres | `POSTGRES_DB` | `noundrystarter` | No |

4. Ensure the Postgres service has a volume mounted at `/var/lib/postgresql/data`
5. Set the web service **Root Directory** to `src/NoundryStarter.Web`
6. Publish the template and update the deploy button URL in this file

---

## Variable Reference

### Required Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `DATABASE_CONNECTION_STRING` | PostgreSQL connection string (or use `DATABASE_URL`) | `${{Postgres.DATABASE_URL}}` |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Production` |
| `FORCE_MIGRATIONS` | Run Bowtie migrations on startup | `true` |

### Automatically Provided by Railway

| Variable | Description |
|----------|-------------|
| `PORT` | Port the app must listen on (handled in Program.cs) |
| `RAILWAY_PUBLIC_DOMAIN` | Public domain assigned to the service |
| `RAILWAY_PRIVATE_DOMAIN` | Internal `*.railway.internal` hostname |

### Connection String Resolution

The application resolves the database connection in this order:

1. `DATABASE_CONNECTION_STRING` env var (Noundry Engine format: `Host=...;Port=...`)
2. `DATABASE_URL` env var (Railway format: `postgresql://user:pass@host:port/db` -- auto-parsed)
3. `DATABASE_PRIVATE_URL` env var (Railway internal networking)
4. `ConnectionStrings:DefaultConnection` from appsettings
5. Development fallback (localhost)

---

## Architecture on Railway

```
Internet
    |
    v
[Railway Edge / TLS Termination]
    |
    v
[NoundryStarter Web]  --private-->  [PostgreSQL]
    port: $PORT                      port: 5432
    /health                          volume: /var/lib/postgresql/data
```

- Railway terminates TLS and forwards HTTP to the app
- `UseForwardedHeaders()` ensures correct HTTPS scheme detection
- PostgreSQL is accessible only via Railway's private network (`*.railway.internal`)
- Health checks at `/health` ensure zero-downtime deployments

---

## Troubleshooting

### App returns 502 / health check fails

- Verify `PORT` binding: the app reads `PORT` env var automatically
- Check build logs: `railway logs -b`
- Check deploy logs: `railway logs -d`

### Database connection fails

- Verify `DATABASE_CONNECTION_STRING` or `DATABASE_URL` is set
- For private networking, use `DATABASE_PRIVATE_URL` for lower latency
- Check the PostgreSQL service is running in the Railway dashboard

### HTTPS redirect loop

- `UseForwardedHeaders()` must run before `UseHttpsRedirection()` (already configured)
- Railway terminates TLS at the edge; the app runs HTTP internally

### CORS errors

- Add your Railway domain to `Cors:AllowedOrigins` in appsettings or set via env var
- In development mode, CORS is permissive by default

### Build fails (NuGet restore)

- `nuget.config` with Noundry package source credentials must be in the build context
- Verify `nuget.config` exists in `src/NoundryStarter.Web/`
