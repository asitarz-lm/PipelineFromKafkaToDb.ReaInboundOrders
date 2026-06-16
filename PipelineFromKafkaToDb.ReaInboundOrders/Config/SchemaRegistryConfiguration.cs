using Confluent.SchemaRegistry;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Config;

public class SchemaRegistryConfiguration
{
    public string? Url { get; set; }

    public AuthCredentialsSource BasicAuthCredentialsSource { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public int RequestTimeoutMs { get; set; } = -1;
}
