using com.adeo.rea.external;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_ReplenishmentRequest
{
    public int id { get; set; } // Auto-incremented primary key

    public string? replenishmentRequestIdentifier { get; set; }
    public string? replenishmentRequestType { get; set; }
    public string? containerNumber { get; set; }
}
