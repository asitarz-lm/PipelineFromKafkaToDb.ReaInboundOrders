namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_CancellationReason
{
    public int id { get; set; } // Auto-incremented primary key

    public string? code { get; set; }
    public string? designation { get; set; }
}
