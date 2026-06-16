using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_InvoicingLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public string? businessUnitIdentifier { get; set; }
    public string? invoicingLocationIdentifier { get; set; }
    public InvoicingLocationType invoicingLocationType { get; set; }
}
