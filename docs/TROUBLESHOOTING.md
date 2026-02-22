# Troubleshooting Guide

Common issues and solutions for NoundryStarter.

## Database Issues

### "Connection refused" or "Could not connect to server"

**Cause:** PostgreSQL is not running or connection string is incorrect.

**Solutions:**
1. Verify PostgreSQL is running:
   ```bash
   # Docker
   docker ps | grep postgres

   # Local installation (Windows)
   Get-Service postgresql*

   # Local installation (macOS/Linux)
   pg_isready
   ```

2. Check your connection string in `.env`:
   ```env
   DATABASE_CONNECTION_STRING=Host=localhost;Port=5432;Database=noundrystarter;Username=postgres;Password=your_password
   ```

3. If using Docker, ensure the container is running:
   ```bash
   docker start noundrystarter-db
   ```

### "Database does not exist"

**Cause:** The database hasn't been created yet.

**Solution:** Create the database manually or let Bowtie migrations create it:
```sql
CREATE DATABASE noundrystarter;
```

Or restart the application - Bowtie will create the database if it doesn't exist.

### "Migration failed"

**Cause:** Schema conflicts or pending migrations.

**Solutions:**
1. Check the migration logs for specific errors
2. Try running with verbose output:
   ```bash
   dotnet run -- --verbose
   ```
3. Drop and recreate the database (development only):
   ```bash
   docker exec noundrystarter-db psql -U postgres -c "DROP DATABASE noundrystarter; CREATE DATABASE noundrystarter;"
   ```

---

## OAuth / Social Login Issues

### "redirect_uri_mismatch"

**Cause:** The callback URL doesn't match what's configured in the OAuth provider.

**Solution:** Ensure exact match in your OAuth provider settings:
- Google: `https://localhost:7100/oauth/callback/google`
- GitHub: `https://localhost:7100/oauth/callback/github`
- Microsoft: `https://localhost:7100/oauth/callback/microsoft`

### Social login buttons not appearing

**Cause:** OAuth credentials not configured or empty.

**Solutions:**
1. Check `.env` has the credentials:
   ```env
   GITHUB_CLIENT_ID=your-client-id
   GITHUB_CLIENT_SECRET=your-client-secret
   ```
2. Restart the application after changing `.env`
3. Verify no extra spaces or quotes in the values

### "Invalid client" error

**Cause:** Client ID or Secret is incorrect.

**Solutions:**
1. Double-check credentials in your OAuth provider dashboard
2. Regenerate the client secret if necessary
3. Ensure no copy/paste issues with hidden characters

---

## Tailwind CSS Issues

### Styles not applying / CSS not generating

**Cause:** Tailbreeze not running or content paths misconfigured.

**Solutions:**
1. Verify `tailwind.config.js` has correct content paths:
   ```js
   content: [
     "./Pages/**/*.{cshtml,razor}",
     "./Views/**/*.cshtml"
   ]
   ```

2. Check that Tailbreeze is included in the project:
   ```xml
   <PackageReference Include="Noundry.Tailbreeze" Version="1.2.1" />
   <PackageReference Include="Noundry.Tailbreeze.Build" Version="1.2.1" />
   ```

3. Clean and rebuild:
   ```bash
   dotnet clean && dotnet build
   ```

### Dynamic classes not working

**Cause:** Tailwind purges unused classes at build time.

**Solution:** Add classes to the safelist in `tailwind.config.js`:
```js
safelist: [
  'bg-red-500',
  'text-green-600',
  // Add your dynamic classes here
]
```

Or use the safelist HTML file: `Styles/noundry-ui-safelist.html`

---

## Hot Reload Issues

### Changes not reflecting when debugging

**Cause:** RuntimeCompilation might not be working.

**Solutions:**
1. Verify RuntimeCompilation is installed:
   ```xml
   <PackageReference Include="Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation" Version="10.0.1" />
   ```

2. Check it's enabled in development:
   ```csharp
   if (builder.Environment.IsDevelopment())
   {
       mvcBuilder.AddRazorRuntimeCompilation();
   }
   ```

3. Ensure `launchSettings.json` has:
   ```json
   "DOTNET_MODIFIABLE_ASSEMBLIES": "Debug"
   ```

### "Unable to apply changes" message

**Cause:** Edit-and-continue doesn't support certain types of changes.

**Solution:** Some changes require a restart:
- Adding/removing files
- Changing namespaces
- Modifying `Program.cs`

For these changes, stop and restart the debugger.

---

## Port Conflicts

### "Address already in use"

**Cause:** Another application is using port 7100 or 5100.

**Solutions:**
1. Find and kill the process:
   ```bash
   # Windows
   netstat -ano | findstr :7100
   taskkill /PID <pid> /F

   # macOS/Linux
   lsof -i :7100
   kill -9 <pid>
   ```

2. Or change the port in `launchSettings.json`:
   ```json
   "applicationUrl": "https://localhost:7101;http://localhost:5101"
   ```

---

## Package Restore Issues

### "Unable to resolve package"

**Cause:** Noundry package source not configured.

**Solution:** Verify `nuget.config` includes:
```xml
<packageSources>
  <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  <add key="Noundry" value="https://api.noundry.dev/nuget/v3/index.json" />
</packageSources>
```

### Package version conflicts

**Cause:** Incompatible package versions.

**Solution:** Clear NuGet cache and restore:
```bash
dotnet nuget locals all --clear
dotnet restore
```

---

## Performance Issues

### Slow page loads in development

**Cause:** Debug mode overhead.

**Solutions:**
1. This is normal in development with debugging attached
2. For performance testing, use Release mode:
   ```bash
   dotnet run -c Release
   ```

### High memory usage

**Cause:** Large datasets or memory leaks.

**Solutions:**
1. Check for proper disposal of database connections
2. Use pagination for large lists
3. Profile with dotnet-trace or Visual Studio diagnostics

---

## Getting More Help

1. **Check the logs:** Look at console output for detailed error messages
2. **Enable detailed errors:** In `appsettings.Development.json`:
   ```json
   "DetailedErrors": true
   ```
3. **Report issues:** [GitHub Issues](https://github.com/noundry/NoundryStarter/issues)
