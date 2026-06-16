namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_InboundOrderIncoterm
{
    public int id { get; set; } // Auto-incremented primary key

    public string? incotermCode { get; set; }
    public string? incotermLocation { get; set; }
    public DateTime? initialDeliveryDateAtIncotermLocation { get; set; }
    public DateTime? deliveryDateAtIncotermLocation { get; set; }
}
