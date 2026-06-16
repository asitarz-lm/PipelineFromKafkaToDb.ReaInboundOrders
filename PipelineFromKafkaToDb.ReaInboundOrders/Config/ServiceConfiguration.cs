namespace PipelineFromKafkaToDb.ReaInboundOrders.Config;

public class ServiceConfiguration
{
    public KafkaConsumerConfiguration? KafkaConsumerConfiguration { get; set; }

    public DatabaseConfiguration? DatabaseConfiguration { get; set; }
}
