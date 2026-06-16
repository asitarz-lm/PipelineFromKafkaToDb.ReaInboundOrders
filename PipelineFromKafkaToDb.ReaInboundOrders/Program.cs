using AutoMapper.Internal;
using Microsoft.EntityFrameworkCore;
using PipelineFromKafkaToDb.ReaInboundOrders;
using PipelineFromKafkaToDb.ReaInboundOrders.AutoMapping;
using PipelineFromKafkaToDb.ReaInboundOrders.Config;
using PipelineFromKafkaToDb.ReaInboundOrders.DbContexts;
using Serilog;
using System.Reflection;

Console.WriteLine("[INFO] The Program is invoked " + (
    args.Length == 0
    ? "without parameters"
    : args.Length == 1
        ? $"with parameter: {args[0]}"
        : $"with parameters: {string.Join(", ", args.Select((s, i) => $"[{i + 1}]:{s}"))}")
);

// Detect if the application is being executed by `dotnet ef`
if (args.Any(arg => arg.Contains("ef")
                 || arg.Contains("--applicationName" /* argument generowany przez polecenie `Add-Migration` w konsoli Visual Studio */)))
{
    Console.WriteLine("[INFO] Skipping host execution because Entity Framework Core command detected. This is intended to handle migrations.");
    return;  // Exit immediately
}

//string workingDirectory = Directory.GetCurrentDirectory();
//string workingDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!;
//string workingDirectory = AppDomain.CurrentDomain.BaseDirectory;
string workingDirectory = AppContext.BaseDirectory;
//string serviceName = AppDomain.CurrentDomain.FriendlyName;
string serviceName = Assembly.GetExecutingAssembly().GetName().Name ?? "PipelineFromKafkaToDb.ReaInboundOrders";
string prodConfigFile = "appsettings.json";
Environment.CurrentDirectory = workingDirectory;
IHostEnvironment? env;
IHost host;

#region Initial logger
    Log.Logger = new LoggerConfiguration()
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .CreateBootstrapLogger(); // <-- Instead of CreateLogger()
#endregion

try
{
    Log.Information("Starting to build the host for the service {ServiceName} ...", serviceName);
    Log.Information("Working directory is {WorkingDirectory}", workingDirectory);
    Log.Information("Configuration file for Production environment is {ConfigurationFile}", prodConfigFile);

    host = Host.CreateDefaultBuilder(args)
        .UseWindowsService(options =>
            // Necessary to start the app as a windows service.
            options.ServiceName = serviceName
        )
        .ConfigureAppConfiguration(o =>
            // Thanks to that appsettings.json (or appsettings.UAT1.json respectively) is being found
            // independently from a location from which exe file is being invoked.
            o.SetBasePath(workingDirectory)
        )
        .ConfigureServices((context, services) =>
		{
            //logger = services.BuildServiceProvider().GetService<ILogger<Program>>();

            env = context.HostingEnvironment;
            Log.Information("Current environment is {Environment}", env.EnvironmentName);

            string? nonProdConfigFile = null;
            bool nonProdConfigFileExists = false;

            // Checking whether service configuration file exists.
            if (env.EnvironmentName == "Production") 
            {
                if (!File.Exists(Path.Combine(workingDirectory, prodConfigFile)))
                    throw new ApplicationException($"{prodConfigFile} file not found");

                Log.Information("Using configuration file {ConfigurationFile}", prodConfigFile);
            }
            else
            {
                nonProdConfigFile = $"appsettings.{env.EnvironmentName}.json";

                if (File.Exists(Path.Combine(workingDirectory, nonProdConfigFile)))
                {
                    nonProdConfigFileExists = true;
                    Log.Information("Using configuration file {ConfigurationFile}", nonProdConfigFile);
                }
                else
                {
                    Log.Warning("Non-production configuration file {NonProductionConfigurationFile} is missing. Using {ConfigurationFile} instead."
                        , nonProdConfigFile, prodConfigFile);
                }
            }

            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                .SetBasePath(workingDirectory)
                .AddJsonFile(path: prodConfigFile, optional: false, reloadOnChange: true);

            if (nonProdConfigFileExists)
                configBuilder.AddJsonFile(path: nonProdConfigFile!, optional: true, reloadOnChange: true);

            // Wczytanie globalnych sekretów (jeœli takie istniej¹).
            configBuilder.AddJsonFile("appsettings.secrets.json", optional: true, reloadOnChange: true);

            // Wczytanie sekretów dedykowanych dla obecnego œrodowiska (np. appsettings.secrets.UAT1.json).
            if (env != null && !string.IsNullOrWhiteSpace(env.EnvironmentName))
            {
                configBuilder.AddJsonFile($"appsettings.secrets.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);
            }

            // Wczytanie zmiennych œrodowiskowych (celowo na samym koñcu, aby nadal mia³y najwy¿szy priorytet nadpisywania).
            configBuilder.AddEnvironmentVariables();

            ServiceConfiguration serviceConfiguration = configBuilder.Build()
                .GetSection(nameof(ServiceConfiguration))!
                .Get<ServiceConfiguration>()!;

            #region Checking whether all required objects & properties exist in service configuration JSON.
            {
                var serviceSectionPath = $"{nameof(ServiceConfiguration)}";
                if (serviceConfiguration == null)
                    throw new ApplicationException($"Missing section '{serviceSectionPath}' in file '{prodConfigFile}'");
                {
                    var kafkaConsumerSectionPath = $"{nameof(ServiceConfiguration)}/{nameof(KafkaConsumerConfiguration)}";
                    var kafkaConsumerConfiguration = serviceConfiguration.KafkaConsumerConfiguration;
                    if (kafkaConsumerConfiguration == null)
                        throw new ApplicationException($"Missing section '{kafkaConsumerSectionPath}' in file '{prodConfigFile}'");
                    {
                        var clientSection = $"{kafkaConsumerSectionPath}/{nameof(ClientConfiguration)}";
                        var clientConfiguration = kafkaConsumerConfiguration.ClientConfiguration;
                        if (clientConfiguration == null)
                            throw new ApplicationException($"Missing section '{clientSection}' in file '{prodConfigFile}'");
                        if (string.IsNullOrWhiteSpace(clientConfiguration.BootstrapServers))
                            throw new ApplicationException($"Key '{clientSection}/{nameof(clientConfiguration.BootstrapServers)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                        if (string.IsNullOrWhiteSpace(clientConfiguration.SaslUsername))
                            throw new ApplicationException($"Key '{clientSection}/{nameof(clientConfiguration.SaslUsername)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                        if (string.IsNullOrWhiteSpace(clientConfiguration.SaslPassword))
                            throw new ApplicationException($"Key '{clientSection}/{nameof(clientConfiguration.SaslPassword)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                    }
                    {
                        var schemaRegistrySectionPath = $"{kafkaConsumerSectionPath}/{nameof(SchemaRegistryConfiguration)}";
                        var schemaRegistryConfiguration = kafkaConsumerConfiguration.SchemaRegistryConfiguration;
                        if (schemaRegistryConfiguration == null)
                            throw new ApplicationException($"Missing section '{schemaRegistrySectionPath}' in file '{prodConfigFile}'");

                        if (string.IsNullOrWhiteSpace(schemaRegistryConfiguration.Url))
                            throw new ApplicationException($"Key '{schemaRegistrySectionPath}/{nameof(schemaRegistryConfiguration.Url)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                        if (string.IsNullOrWhiteSpace(schemaRegistryConfiguration.Username))
                            throw new ApplicationException($"Key '{schemaRegistrySectionPath}/{nameof(schemaRegistryConfiguration.Username)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                        if (string.IsNullOrWhiteSpace(schemaRegistryConfiguration.Password))
                            throw new ApplicationException($"Key '{schemaRegistrySectionPath}/{nameof(schemaRegistryConfiguration.Password)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                        if (schemaRegistryConfiguration.RequestTimeoutMs < 0)
                            throw new ApplicationException($"Key '{schemaRegistrySectionPath}/{nameof(schemaRegistryConfiguration.RequestTimeoutMs)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned");
                    }
                    if (string.IsNullOrWhiteSpace(kafkaConsumerConfiguration.TopicName))
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.TopicName)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                    if (string.IsNullOrWhiteSpace(kafkaConsumerConfiguration.GroupId))
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.GroupId)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                    if (kafkaConsumerConfiguration.CommitOffset == null)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.CommitOffset)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                    if (kafkaConsumerConfiguration.PipelineStatusCheckMs < 1000)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.PipelineStatusCheckMs)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned (minimum acceptable value is 1000)");
                    if (kafkaConsumerConfiguration.MaxNumberOfRestartsOnFailure < 0)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.MaxNumberOfRestartsOnFailure)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned");
                    if (kafkaConsumerConfiguration.SecondsToRestoreNumberOfRestarts < 0)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.SecondsToRestoreNumberOfRestarts)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned");
                    if (kafkaConsumerConfiguration.PauseMsWhenTopicPartitionEOF < 0)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.PauseMsWhenTopicPartitionEOF)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned");
                    if (kafkaConsumerConfiguration.DiagnosticSleepMsAfterConsumedMessage < 0)
                        throw new ApplicationException($"Key '{kafkaConsumerSectionPath}/{nameof(kafkaConsumerConfiguration.DiagnosticSleepMsAfterConsumedMessage)}' in file '{prodConfigFile}' is missing or has an incorrect value assigned");
                }
                {
                    var databaseSectionPath = $"{nameof(ServiceConfiguration)}/{nameof(DatabaseConfiguration)}";
                    var databaseConfiguration = serviceConfiguration.DatabaseConfiguration;
                    if (databaseConfiguration == null)
                        throw new ApplicationException($"Missing section '{databaseConfiguration}' in file '{prodConfigFile}'");
                    {
                        if (string.IsNullOrWhiteSpace(databaseConfiguration.StreamsConnectionString))
                            throw new ApplicationException($"Key '{databaseSectionPath}/{nameof(databaseConfiguration.StreamsConnectionString)}' in file '{prodConfigFile}' is missing, empty or has an incorrect value assigned");
                    }
                }
            }
            #endregion

            services.AddDbContextFactory<StreamsDbContext>(options =>
            {
                //options.UseSqlServer(serviceConfiguration!.DatabaseConfiguration!.StreamsConnectionString!);
                options.UseSqlServer(
                    serviceConfiguration!.DatabaseConfiguration!.StreamsConnectionString!,
                    sqlOptions => sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", StreamsDbContext.SCHEMA_NAME)
                );
            });

            //services.AddDbContextFactory<RepoDbContext>(options =>
            //{
            //    options.UseSqlServer(serviceConfiguration!.DatabaseConfiguration!.RepoConnectionString!, o =>
            //    {
            //        o.EnableRetryOnFailure();
            //    });
            //});

            services.AddAutoMapper(cfg =>
            {
                // [ZABEZPIECZENIE CVE-2026-32933]
                // Globalne wymuszenie limitu g³êbokoœci mapowania (MaxDepth) ³ata lukê bezpieczeñstwa w AutoMapperze 14.
                // Brak tego limitu sprawia, ¿e przy bardzo g³êboko zagnie¿d¿onych lub zapêtlonych obiektach
                // AutoMapper wchodzi w nieskoñczon¹ rekurencjê, co rzuca nieprzechwytywalny wyj¹tek StackOverflowException
                // i natychmiast ca³kowicie wy³¹cza aplikacjê (podatnoœæ na ataki typu Denial of Service - DoS).
                // U¿ywamy rozszerzenia .Internal(), poniewa¿ od wersji 11.0 zaawansowane API globalne zosta³o ukryte.
                // Ta ³atka pozwala nam bezpiecznie pozostaæ przy darmowej wersji biblioteki (licencja MIT).
                cfg.Internal().ForAllMaps((typeMap, mappingExpression) =>
                {
                    mappingExpression.MaxDepth(32);
                });
                cfg.AddProfile<AvroToReaInboundOrderMappingProfile>();
            });

            services.AddSingleton(serviceProvider => serviceConfiguration);

            services.AddHostedService<ServiceWorker>();
        })
        .ConfigureLogging((hostingContext, loggingBuilder) =>
        {
            loggingBuilder.ClearProviders();
            //loggingBuilder.AddJsonConsole(options =>
            //{
            //    options.IncludeScopes = false;
            //    options.TimestampFormat = "hh:mm:ss ";
            //    options.JsonWriterOptions = new JsonWriterOptions
            //    {
            //        Indented = true
            //    };
            //});
        })
        .UseSerilog((hostingContext, services, configuration) => configuration
            .ReadFrom.Configuration(hostingContext.Configuration)
            .ReadFrom.Services(services)
        )
        .Build();

    /*
    // Apply database migrations before running the service.
    using (var scope = host.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<StreamsDbContext>();
        if (dbContext == null)
        {
            throw new ArgumentNullException(nameof(dbContext), $"Database context {nameof(StreamsDbContext)} could not be resolved.");
        }
        dbContext.Database.Migrate();
    }
    */
}
catch (Exception ex)
{
    Log.Fatal("The service threw the {Error}:\n{ErrorMessage}", ex.GetType(), ex.Message);
    return;
}

await host.RunAsync();
