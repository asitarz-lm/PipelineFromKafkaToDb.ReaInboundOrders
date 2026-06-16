using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class InboundOrderLineGoodsReceiving
{
    public int id { get; set; } // Auto-incremented primary key
    public int inboundOrderLineId { get; set; } // Foreign key

    public string? goodsReceivingIdentifier { get; set; }

    public string? goodsReceivingLineIdentifier { get; set; }

    public string? shippingLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.businessUnitIdentifier
    public string? shippingLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationIdentifier
    public string? shippingLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationGLN
    public ShippingLocationType shippingLocationType { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationType

    public string? deliveryLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.businessUnitIdentifier
    public string? deliveryLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationIdentifier
    public string? deliveryLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationGLN
    public DeliveryLocationType deliveryLocationType { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationType

    public DateTime? inboundOrderLineGoodsReceivingStartDate { get; set; }

    public DateTime? inboundOrderLineGoodsReceivingClosedDate { get; set; }

    public string? shipmentLoadingIdentifier { get; set; }

    public string? deliveryNoteNumber { get; set; }

    public double? deliveryNoteQuantity { get; set; }

    public IList<ReceivedQuantity>? receivedQuantity { get; set; }


    public InboundOrderLine? inboundOrderLine { get; set; } // Navigation property
}
