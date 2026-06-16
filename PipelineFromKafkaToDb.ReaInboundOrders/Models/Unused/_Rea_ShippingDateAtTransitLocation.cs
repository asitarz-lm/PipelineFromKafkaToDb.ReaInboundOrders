namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_ShippingDateAtTransitLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public DateTime? initialShippingDateAtTransitLocation { get; set; }
    public DateTime? shippingDateAtTransitLocation { get; set; }
}
