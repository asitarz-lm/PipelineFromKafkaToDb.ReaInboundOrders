using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.DbContexts;

public class StreamsDbContext : DbContext
{
    public const string SCHEMA_NAME = "fromKafka_ReaInboundOrder";

    const string ROW_INSERT_DATETIME_FIELD_NAME = "rowInsertDatetime";

    public DbSet<AdditionalDescription> AdditionalDescriptions => Set<AdditionalDescription>();
    public DbSet<InboundOrder> InboundOrders => Set<InboundOrder>();
    public DbSet<InboundOrderLine> InboundOrderLines => Set<InboundOrderLine>();
    public DbSet<InboundOrderLineGoodsReceiving> InboundOrderLineGoodsReceivings => Set<InboundOrderLineGoodsReceiving>();
    public DbSet<InboundOrderLineShipmentLoading> InboundOrderLineShipmentLoadings => Set<InboundOrderLineShipmentLoading>();
    public DbSet<ReceivedQuantity> ReceivedQuantities => base.Set<ReceivedQuantity>();

    public StreamsDbContext(DbContextOptions<StreamsDbContext> options) : base(options) { }

    public override int SaveChanges()
    {
        SetOrCorrectDateTimeValuesIfNeeded();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetOrCorrectDateTimeValuesIfNeeded();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 1. Set shadow property 'rowInsertDatetime' value as current UTC in all entities writeable to database (i.e non-"owned" entities).
    /// 2. Correct each DateTime property when its value is out of MSSQL datetime range, (for example typical `0001-01-01` which is lower than `1753-01-01`).
    /// </summary>
    private void SetOrCorrectDateTimeValuesIfNeeded()
    {
        DateTime rowInsertDatetime = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.ClrType == typeof(DateTime) && property.CurrentValue is DateTime dateTimeValue)
                    {
                        if (property.Metadata.Name == ROW_INSERT_DATETIME_FIELD_NAME && !entry.Metadata.IsOwned())
                            property.CurrentValue = rowInsertDatetime; // Set current datetime.
                        else if (dateTimeValue < new DateTime(1753, 1, 1)) // Minimal datetime value in MSSQL server.
                            property.CurrentValue = new DateTime(1753, 1, 1, 0, 0, 0);
                        else if (dateTimeValue > new DateTime(9999, 12, 31, 23, 59, 59)) // Maximal datetime value in MSSQL server.
                            property.CurrentValue = new DateTime(9999, 12, 31, 23, 59, 59);
                    }
                }
            }
        }
    }

    #region Logging to console
    //public static readonly ILoggerFactory MyLoggerFactory = LoggerFactory.Create(builder =>
    //{
    //    builder.AddConsole(); // Logs to the console
    //});

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder
    //        .UseLoggerFactory(MyLoggerFactory) // Enable logging
    //        .EnableSensitiveDataLogging(); // Show parameter values in logs
    //}
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(SCHEMA_NAME);

        // Załadowanie mapowania z plików (tutaj budują się m.in. klucze obce i specyficzne limity)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StreamsDbContext).Assembly);

        #region Inicjalizacja / propagacja reguł i właściwości na poziomie globalnym

            #region Reguły dla właściwości (string i enum) + dodatkowe kolumny

                foreach (var entityType in modelBuilder.Model.GetEntityTypes())
                {
                    foreach (var property in entityType.GetProperties())
                    {
                        // Pobieramy typ właściwości (uwzględniając typy nullowalne jak "OwnerType?")
                        var propertyType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;

                        // Reguły dla typów ENUM
                        if (propertyType.IsEnum)
                        {
                            property.SetProviderClrType(typeof(string)); // Zapisz w bazie jako string.
                            if (property.GetMaxLength() == null) // Ustawiamy tylko dla wartości dotychczas nie ustawionych.
                            {
                                property.SetMaxLength(50);  // Limit 50 znaków.
                            }
                            property.SetIsUnicode(false);   // Typ VARCHAR (brak Unicode).
                        }
                        // Reguły dla typu STRING
                        else if (propertyType == typeof(string))
                        {
                            if (property.GetMaxLength() == null) // Ustawiamy tylko dla wartości dotychczas nie ustawionych.
                            {
                                property.SetMaxLength(50);   // Limit 50 znaków.
                            }
                            property.SetIsUnicode(false);    // Typ VARCHAR (brak Unicode).
                        }
                    }

                    // Dodanie kolumny 'rowInsertDatetime'
                    if (!entityType.IsOwned()) // Only non-"owned" entities have corresponding tables in database.
                    {
                        modelBuilder.Entity(entityType.ClrType)
                            .Property<DateTime>(ROW_INSERT_DATETIME_FIELD_NAME) // Add the column implicitly
                            .HasColumnType("datetime")            // Set type to datetime instead of default datetime2(7)
                            .HasDefaultValueSql("GETUTCDATE()");  // Default value in SQL Server (but this doesn't set default value in EF property !)
                    }
                }

            #endregion

            #region Reguły dla relacji (kaskadowe usuwanie encji powiązanych kluczem obcym)

                var allForeignKeys = modelBuilder.Model.GetEntityTypes()
                                                       .SelectMany(e => e.GetForeignKeys());

                foreach (var foreignKey in allForeignKeys)
                {
                    foreignKey.DeleteBehavior = DeleteBehavior.Cascade;
                }

            #endregion

        #endregion
    }
}
