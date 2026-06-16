namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class AdditionalDescription
{
    public int id { get; set; } // Auto-incremented primary key
    public int inboundOrderLineId { get; set; } // Foreign key

    public string? additionalDescription { get; set; }

    public InboundOrderLine? inboundOrderLine { get; set; } // Navigation property
}
