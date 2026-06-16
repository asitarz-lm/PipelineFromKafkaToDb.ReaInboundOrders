namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_DeliveryDateAtTransitLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public DateTime? initialDeliveryDateAtTransitLocation { get; set; }
    public DateTime? deliveryDateAtTransitLocation { get; set; }
}
