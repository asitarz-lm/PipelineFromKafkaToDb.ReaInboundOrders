using com.adeo.rea.locations;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class InboundOrderLineShipmentLoading
{
    public int id { get; set; } // Auto-incremented primary key
    public int inboundOrderLineId { get; set; } // Foreign key

    public string? shipmentLoadingIdentifier { get; set; }

    public string? shipmentLoadingShipUnitIdentifier { get; set; }

    public string? shipmentLoadingShipUnitLineIdentifier { get; set; }

    public string? shippingLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.businessUnitIdentifier
    public string? shippingLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationIdentifier
    public string? shippingLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationGLN
    public ShippingLocationType shippingLocationType { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationType

    public string? deliveryLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.businessUnitIdentifier
    public string? deliveryLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationIdentifier
    public string? deliveryLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationGLN
    public DeliveryLocationType deliveryLocationType { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationType

    public DateTime? inboundOrderLineShipmentLoadingDate { get; set; }

    public double? inboundOrderLineProductQuantityAssignedOnShipmentLoading { get; set; }

    public double? inboundOrderLineShippedQuantity { get; set; }

    public string? inboundOrderLineShipmentLoadingStatus { get; set; }

    public DateTime? inboundOrderLineGoodsReceivingStartDate { get; set; }

    public string? goodsReceivingIdentifier { get; set; }


    public InboundOrderLine? inboundOrderLine { get; set; } // Navigation property
}
