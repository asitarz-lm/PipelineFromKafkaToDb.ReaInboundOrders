using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_ShippingLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public string? businessUnitIdentifier { get; set; }
    public string? shippingLocationIdentifier { get; set; }
    public string? shippingLocationGLN { get; set; }
    public ShippingLocationType shippingLocationType { get; set; }
}
