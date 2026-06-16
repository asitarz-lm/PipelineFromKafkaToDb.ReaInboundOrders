using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PipelineFromKafkaToDb.ReaInboundOrders.DbContexts
{
    /// <summary>
    /// !!! KLASA NIEZBĘDNA DO OBSŁUGI MIGRACJI ENTITY FRAMEWORK, NIE USUWAĆ !!!
    /// </summary>
    /// <remarks>
    /// When running migrations, command `Add-Migration` does not use your service configuration.
    /// It tries to construct your DbContext on its own, and if it fails, the migration command crashes.
    /// When you run a command like `Add-Migration` or `Update-Database`, Entity Framework Core
    /// will automatically look for a class implementing IDesignTimeDbContextFactory<T>.
    /// If it finds StreamsDbContextFactory, it will use that factory instead of running your Host.CreateDefaultBuilder startup code.
    /// You do not need to manually invoke StreamsDbContextFactory in your code.
    /// The StreamsDbContextFactory should be in the same assembly as your DbContext.
    /// </remarks>
    public class StreamsDbContextFactory : IDesignTimeDbContextFactory<StreamsDbContext>
    {
        public StreamsDbContext CreateDbContext(string[] args)
        {
            Console.WriteLine($"[DEBUG] Executing {nameof(StreamsDbContextFactory)}.{nameof(CreateDbContext)}() ...");
            Console.WriteLine($"[DEBUG] It is intended to be automatically invoked for handling Entity Framework Core migrations");

            var basePath = Directory.GetCurrentDirectory();
            Console.WriteLine($"[DEBUG] Base Path: {basePath}");

            // Detect the environment (default to Production)
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
            Console.WriteLine($"[DEBUG] Detected Environment: {environment}");

            // Choose the correct config file based on environment
            var configFile = environment == "Production" ? "appsettings.json" : $"appsettings.{environment}.json";
            Console.WriteLine($"[DEBUG] Using Config File: {configFile}");

            var configPath = Path.Combine(basePath, configFile);
            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException($"[ERROR] Configuration file '{configPath}' not found!");
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile(configFile, optional: true, reloadOnChange: true)
                .Build();

            // Get connection string from nested JSON path
            var connectionString = configuration
                .GetSection("ServiceConfiguration:DatabaseConfiguration")
                .GetValue<string>("StreamsConnectionString");

            Console.WriteLine($"[DEBUG] Loaded Connection String: {connectionString}");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("[ERROR] Connection string is missing or empty in configuration.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<StreamsDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new StreamsDbContext(optionsBuilder.Options);
        }
    }
}
