using System.Data;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Noundry.Authnz.Extensions;
using Noundry.Authnz.Models;
using Noundry.Tuxedo.Bowtie.Core;
using NoundryStarter.Web.Models;
using NoundryStarter.Web.Services;
using Npgsql;
using Serilog;
using Tailbreeze.Extensions;
using BowtieDI = Noundry.Tuxedo.Bowtie.Extensions.ServiceCollectionExtensions;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting NoundryStarter...");

    var builder = WebApplication.CreateBuilder(args);

    // Logging
    builder.Host.UseSerilog((context, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .WriteTo.Console());

    // Database connection (Railway injects DATABASE_URL; local dev uses appsettings or env var)
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? Environment.GetEnvironmentVariable("DATABASE_URL")
        ?? Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")
        ?? throw new InvalidOperationException(
            "No database connection string found. Set ConnectionStrings:DefaultConnection in appsettings, or DATABASE_URL / DATABASE_CONNECTION_STRING environment variable.");

    var dataSource = NpgsqlDataSource.Create(connectionString);
    builder.Services.AddSingleton(dataSource);
    builder.Services.AddScoped<IDbConnection>(sp =>
    {
        var ds = sp.GetRequiredService<NpgsqlDataSource>();
        return ds.OpenConnection();
    });

    // Bowtie schema migrations
    BowtieDI.AddBowtie(builder.Services);

    // Application services
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<INotificationService, NotificationService>();
    builder.Services.AddScoped<DatabaseSeeder>();

    // Razor Pages
    builder.Services.AddRazorPages(options =>
    {
        options.Conventions.AuthorizeFolder("/");
        options.Conventions.AuthorizeFolder("/Dashboard");
        options.Conventions.AuthorizeFolder("/Customers");
        options.Conventions.AuthorizeFolder("/Settings");
        options.Conventions.AllowAnonymousToPage("/Login");
        options.Conventions.AllowAnonymousToPage("/Register");
        options.Conventions.AllowAnonymousToPage("/ForgotPassword");
        options.Conventions.AllowAnonymousToPage("/Error");
    });

    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddMvc().AddRazorRuntimeCompilation();
    }

    // Bridge simple env vars into .NET configuration (Railway / Docker friendly)
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:google:ClientId", "GOOGLE_CLIENT_ID");
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:google:ClientSecret", "GOOGLE_CLIENT_SECRET");
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:github:ClientId", "GITHUB_CLIENT_ID");
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:github:ClientSecret", "GITHUB_CLIENT_SECRET");
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:microsoft:ClientId", "MICROSOFT_CLIENT_ID");
    BridgeEnvVar(builder.Configuration, "OAuth:Providers:microsoft:ClientSecret", "MICROSOFT_CLIENT_SECRET");

    // Authentication (Noundry.Authnz)
    builder.Services.AddNoundryOAuth(builder.Configuration, options =>
    {
        options.OnOAuthSuccess = async context =>
        {
            var userService = context.GetRequiredService<IUserService>();

            var email = context.UserInfo.Email?.ToLowerInvariant();

            // Handle missing email (common with GitHub)
            if (string.IsNullOrWhiteSpace(email))
            {
                if (context.UserInfo.Provider == "github")
                {
                    var login = context.UserInfo.AdditionalClaims.TryGetValue("login", out var l)
                        ? l?.ToString() : null;
                    if (!string.IsNullOrWhiteSpace(login))
                        email = $"{context.UserInfo.Id}+{login}@users.noreply.github.com";
                }

                if (string.IsNullOrWhiteSpace(email))
                    return OAuthSuccessResult.WithRedirect("/Login?error=no-email");
            }

            // Find or create user
            var user = await userService.GetByEmailAsync(email);

            if (user == null)
            {
                var newUser = new User
                {
                    Email = email,
                    FirstName = context.UserInfo.FirstName
                        ?? context.UserInfo.Name?.Split(' ').FirstOrDefault() ?? "User",
                    LastName = context.UserInfo.LastName
                        ?? context.UserInfo.Name?.Split(' ').Skip(1).FirstOrDefault() ?? "",
                    AvatarUrl = context.UserInfo.AvatarUrl,
                    Provider = context.UserInfo.Provider,
                    ProviderId = context.UserInfo.Id,
                    Role = "User",
                    IsActive = true
                };
                user = await userService.CreateAsync(newUser);
            }

            if (!user.IsActive)
                return OAuthSuccessResult.WithRedirect("/Login?error=inactive");

            await userService.UpdateLastLoginAsync(user.Id);

            return new OAuthSuccessResult
            {
                AdditionalClaims =
                [
                    new("app_user_id", user.Id.ToString()),
                    new(ClaimTypes.Email, user.Email),
                    new(ClaimTypes.Name, user.FullName),
                    new(ClaimTypes.Role, user.Role),
                    new("avatar_url", user.AvatarUrl ?? "")
                ],
                OverrideRedirectUri = "/Dashboard"
            };
        };
    });

    // Tailwind CSS (Noundry.Tailbreeze)
    builder.Services.AddTailbreeze(options =>
    {
        options.TailwindVersion = "4";
        options.InputCssPath = "Styles/app.css";
        options.OutputCssPath = "css/app.css";
        options.EnableHotReload = builder.Environment.IsDevelopment();
    });

    // Session
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromHours(2);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.Name = ".NoundryStarter.Session";
    });

    // Antiforgery
    builder.Services.AddAntiforgery(options =>
    {
        options.HeaderName = "X-CSRF-TOKEN";
    });

    // Rate limiting
    builder.Services.AddRateLimiter(options =>
    {
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            RateLimitPartition.GetTokenBucketLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 200,
                    ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                    TokensPerPeriod = 200,
                    AutoReplenishment = true
                }));
    });

    // Health checks
    builder.Services.AddHealthChecks();

    var app = builder.Build();

    // Run Bowtie schema migrations
    Log.Information("Running Bowtie database migrations...");
    try
    {
        var synchronizer = app.Services.GetRequiredService<DatabaseSynchronizer>();
        var assembly = typeof(User).Assembly;
        var forceMigrations = app.Environment.IsDevelopment() ||
            Environment.GetEnvironmentVariable("FORCE_MIGRATIONS") == "true";

        await synchronizer.SynchronizeAsync(
            assemblyPath: assembly.Location,
            connectionString: connectionString,
            provider: DatabaseProvider.PostgreSQL,
            defaultSchema: "public",
            dryRun: false,
            outputFile: null,
            force: forceMigrations);

        Log.Information("Database migrations completed");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Database migration failed");
        throw;
    }

    // Seed demo data in development
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    // Middleware pipeline
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // Security headers (early in pipeline to cover all responses)
    app.Use(async (context, next) =>
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
        context.Response.Headers["Content-Security-Policy"] = string.Join("; ",
            "default-src 'self'",
            "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.jsdelivr.net https://unpkg.com",
            "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com",
            "font-src 'self' https://fonts.gstatic.com",
            "img-src 'self' data: https:",
            "frame-ancestors 'none'");

        if (!context.Request.Host.Host.Contains("localhost"))
        {
            context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
        }

        await next();
    });

    // Railway terminates TLS at the proxy; only redirect in local dev
    if (app.Environment.IsDevelopment())
        app.UseHttpsRedirection();

    app.UseStaticFiles();
    app.UseTailbreeze();
    app.UseRouting();
    app.UseRateLimiter();
    app.UseNoundryOAuth();
    app.UseSession();
    app.UseAntiforgery();
    app.UseAuthorization();

    app.MapRazorPages();
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Maps a simple environment variable (e.g. GOOGLE_CLIENT_ID) into the .NET
// configuration tree (e.g. OAuth:Providers:google:ClientId) so libraries that
// read IConfiguration work with flat Railway / Docker env vars.
static void BridgeEnvVar(ConfigurationManager config, string configPath, string envVarName)
{
    var value = Environment.GetEnvironmentVariable(envVarName);
    if (!string.IsNullOrEmpty(value))
        config[configPath] = value;
}
