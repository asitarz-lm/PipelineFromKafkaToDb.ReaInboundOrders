namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _InboundOrderLineDeliveryDateAtDeliveryLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public DateTime initialInboundOrderLineDeliveryDateAtDeliveryLocation { get; set; }
    public DateTime? inboundOrderLineDeliveryDateAtDeliveryLocation { get; set; }
}
