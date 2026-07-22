using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace akademiaAPI.Data
{
    // Factory utilisée uniquement par les outils EF Core au design-time (Add-Migration, Update-Database)
    public class akademiaDbContextFactory : IDesignTimeDbContextFactory<akademiaDbContext>
    {
        public akademiaDbContext CreateDbContext(string[] args)
        {
            // Construire la configuration sans exécuter Program.cs
            var basePath = Directory.GetCurrentDirectory();
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<akademiaDbContext>();

            var connectionString = configuration.GetConnectionString("AkademiaConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Aucune chaîne de connexion 'AkademiaConnection' n'a été trouvée dans appsettings.json");
            }

            optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21)));

            return new akademiaDbContext(optionsBuilder.Options);
        }
    }
}


