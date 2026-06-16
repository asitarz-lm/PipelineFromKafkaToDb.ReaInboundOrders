using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_DeliveryLocation
{
    public int id { get; set; } // Auto-incremented primary key

    public string? businessUnitIdentifier { get; set; }
    public string? deliveryLocationIdentifier { get; set; }
    public string? deliveryLocationGLN { get; set; }
    public DeliveryLocationType deliveryLocationType { get; set; }
}
