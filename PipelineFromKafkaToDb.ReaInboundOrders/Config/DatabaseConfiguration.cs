namespace PipelineFromKafkaToDb.ReaInboundOrders.Config;

public class DatabaseConfiguration
{
    public string? StreamsConnectionString { get; set; }

    //public string? RepoConnectionString { get; set; }

    public bool WriteOnlyOrdersForBU006 { get; set; }
}
