using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_TransitLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public string? businessUnitIdentifier { get; set; }
    public string? transitLocationIdentifier { get; set; }
    public string? transitLocationGLN { get; set; }
    public TransitLocationType transitLocationType { get; set; }
}
