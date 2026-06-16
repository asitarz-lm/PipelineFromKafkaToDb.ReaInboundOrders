namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_DeliveryDateAtDeliveryLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public DateTime? initialDeliveryDateAtDeliveryLocation { get; set; }
    public DateTime? deliveryDateAtDeliveryLocation { get; set; }
}
