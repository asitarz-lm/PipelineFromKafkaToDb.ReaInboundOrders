using Confluent.Kafka;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Config;

public class ClientConfiguration
{
    public string? BootstrapServers { get; set; }

    public SecurityProtocol SecurityProtocol { get; set; }

    public SaslMechanism SaslMechanism { get; set; }

    public string? SaslUsername { get; set; }

    public string? SaslPassword { get; set; }
}
