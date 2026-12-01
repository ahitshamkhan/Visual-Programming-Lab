# VP Lab 11 - ASP.NET Core Web API

This folder contains the source project for VP Lab 11. It uses ASP.NET Core, Entity Framework Core, and PostgreSQL.

## Run locally

1. Install the .NET 10 SDK and PostgreSQL.
2. In PowerShell, set the connection string for your local PostgreSQL database (replace the example password):

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=VP Lab 11;Username=postgres;Password=YOUR_PASSWORD"
   ```

3. Restore and run the project:

   ```powershell
   dotnet run --project "VP lab 11 MVP WEB API.csproj"
   ```

The local `appsettings.Development.json` is intentionally not included because it contains machine-specific database credentials. Configure your own connection string as shown above.
