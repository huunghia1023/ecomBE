using ecomBE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Infrastructure.Data.DesignTime
{
    public class AppDbContextFactory: IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            var configuration = BuildConfiguration();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in appsettings.json. " +
                    "Please ensure the connection string is properly configured.");
            }

            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }

        private static IConfigurationRoot BuildConfiguration()
        {
            var basePath = Directory.GetCurrentDirectory();

            var webApiPath = Path.Combine(basePath, "..", "ecomBE.WebAPI");

            if (!Directory.Exists(webApiPath))
            {
                var alternativePaths = new[]
                {
                    Path.Combine(basePath, "ecomBE.WebAPI"),
                    Path.Combine(basePath, "..", "..", "ecomBE.WebAPI"),
                    Path.GetFullPath(Path.Combine(basePath, @"..\ecomBE.WebAPI"))
                };

                foreach (var path in alternativePaths)
                {
                    if (Directory.Exists(path))
                    {
                        webApiPath = path;
                        break;
                    }
                }
            }

            var settingsPath = Path.Combine(webApiPath, "appsettings.json");
            if (!File.Exists(settingsPath))
            {
                throw new FileNotFoundException(
                    $"appsettings.json not found at expected location: {settingsPath}. " +
                    $"Current directory: {basePath}");
            }

            var builder = new ConfigurationBuilder()
                .SetBasePath(webApiPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in configuration. " +
                    "Please check your appsettings.json file.");
            }

            return configuration;
        }
    }
}
