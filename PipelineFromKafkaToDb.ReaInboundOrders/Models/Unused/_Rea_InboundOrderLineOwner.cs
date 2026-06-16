using com.adeo.supply.inboundOrder.V2;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _InboundOrderLineOwner
{
    public int id { get; set; } // Auto-incremented primary key

    public OwnerType? inboundOrderLineOwnerType { get; set; }
    public string? inboundOrderLineOwnerIdentifier { get; set; }
}
