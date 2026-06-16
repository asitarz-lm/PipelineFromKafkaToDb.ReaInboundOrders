namespace PipelineFromKafkaToDb.ReaInboundOrders.Config;

public class KafkaConsumerConfiguration
{
    public ClientConfiguration? ClientConfiguration { get; set; }

    public SchemaRegistryConfiguration? SchemaRegistryConfiguration { get; set; }

    public string? TopicName { get; set; }

    public string? GroupId { get; set; }

    /// <summary>
    /// Whether to commit the offset after a Kafka message is successfully received (or written in the database when applicable).
    /// </summary>
    /// <remarks>
    /// Value = false is intended for diagnostics.
    /// </remarks>
    public bool? CommitOffset { get; set; }

    /// <summary>
    /// The period (in milliseconds) at which the Service Worker checks whether the pipeline is running.
    /// </summary>
    public int PipelineStatusCheckMs { get; set; }

    /// <summary>
    /// Maximum number of restarts of the pipeline.
    /// </summary>
    public int MaxNumberOfRestartsOnFailure { get; set; } = -1;

    /// <summary>
    /// The number of seconds after which the pipeline restarts number will be restored.
    /// </summary>
    public int SecondsToRestoreNumberOfRestarts { get; set; } = -1;

    /// <summary>
    /// The period (in milliseconds) that the pipeline pauses when the EOF of a topic partition is detected.
    /// </summary>
    public int PauseMsWhenTopicPartitionEOF { get; set; } = -1;

    public int DiagnosticSleepMsAfterConsumedMessage { get; set; }
}
