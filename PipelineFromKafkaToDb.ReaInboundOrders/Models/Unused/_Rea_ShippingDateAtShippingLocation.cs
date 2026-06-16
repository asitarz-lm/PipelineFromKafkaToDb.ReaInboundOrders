namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_ShippingDateAtShippingLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public DateTime? initialShippingDateAtShippingLocation { get; set; }
    public DateTime? shippingDateAtShippingLocation { get; set; }
}
