namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_Product
{
    public int id { get; set; } // Auto-incremented primary key

    public string? productReferenceBU { get; set; }
    public string? productReferenceADEO { get; set; }
    public string? productGTIN { get; set; }
}
