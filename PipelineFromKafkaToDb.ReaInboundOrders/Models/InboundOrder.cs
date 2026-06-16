using com.adeo.rea.external;
using com.adeo.rea.locations;
using com.adeo.supply.inboundOrder.V2;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class InboundOrder
{
    public int id { get; set; } // Auto-incremented primary key

    public string inboundOrderEventType { get; set; } = string.Empty; // Populated dynamically by AutoMapper

    public string? longIdentifier { get; set; }

    public string? inboundOrderNumber { get; set; }

    public InboundOrderStatus status { get; set; }

    public string? requestIdentifier { get; set; }

    public string? replenishmentRequestIdentifier { get; set; } // Mapped from  com.adeo.rea.external.ReplenishmentRequest.replenishmentRequest
    public string? replenishmentRequestType { get; set; } // Mapped from  com.adeo.rea.external.ReplenishmentRequest.replenishmentRequestType
    public string? containerNumber { get; set; } // Mapped from  com.adeo.rea.external.ReplenishmentRequest.replenishmentRequestType

    public SupplyChainCircuitType supplyChainCircuitType { get; set; } // Mapped from  com.adeo.rea.external.SupplyChainCircuit.supplyChainCircuitType

    public string? linkedInboundOrderLongIdentifier { get; set; }

    public string? linkedInboundOrderNumber { get; set; }

    public string? comment { get; set; }

    public DateTime? closureDate { get; set; }

    public DateTime? cancellationDate { get; set; }
    public string? cancellationReasonCode { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.CancellationReason.code
    public string? cancellationReasonDesignation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.CancellationReason.designation

    public string? userIdentifier { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.UserIdentifier.technicalAccountIdentifier

    public string? incotermCode { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderIncoterm.incotermCode
    public string? incotermLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderIncoterm.incotermLocation
    public DateTime? initialDeliveryDateAtIncotermLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderIncoterm.initialDeliveryDateAtIncotermLocation
    public DateTime? deliveryDateAtIncotermLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderIncoterm.deliveryDateAtIncotermLocation

    public ReplenishmentCircuitType replenishmentCircuitType { get; set; } // Mapped from  com.adeo.rea.external.ReplenishmentCircuit.replenishmentCircuitType

    public InboundOrderSource? source { get; set; }

    public string? inboundOrderOrderingCompanyIdentifier { get; set; }

    public DateTime? receivedDate { get; set; }

    public DateTime? approvalDate { get; set; }

    public DateTime? preparationStartDate { get; set; }

    public string? shippingLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.businessUnitIdentifier
    public string? shippingLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationIdentifier
    public string? shippingLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationGLN
    public ShippingLocationType shippingLocationType { get; set; } // Mapped from  com.adeo.rea.locations.ShippingLocation.shippingLocationType

    public string? transitLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.TransitLocation.businessUnitIdentifier
    public string? transitLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.TransitLocation.transitLocationIdentifier
    public string? transitLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.TransitLocation.transitLocationGLN
    public TransitLocationType transitLocationType { get; set; } // Mapped from  com.adeo.rea.locations.TransitLocation.transitLocationType

    public string? deliveryLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.businessUnitIdentifier
    public string? deliveryLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationIdentifier
    public string? deliveryLocationGLN { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationGLN
    public DeliveryLocationType deliveryLocationType { get; set; } // Mapped from  com.adeo.rea.locations.DeliveryLocation.deliveryLocationType

    public string? invoicingLocationBusinessUnitIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.InvoicingLocation.businessUnitIdentifier
    public string? invoicingLocationIdentifier { get; set; } // Mapped from  com.adeo.rea.locations.InvoicingLocation.invoicingLocationIdentifier
    public string? invoicingLocationGLN { get; set; }
    public InvoicingLocationType invoicingLocationType { get; set; } // Mapped from  com.adeo.rea.locations.InvoicingLocation.invoicingLocationType

    public DateTime? initialShippingDateAtShippingLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.ShippingDateAtShippingLocation.initialShippingDateAtShippingLocation
    public DateTime? shippingDateAtShippingLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.ShippingDateAtShippingLocation.shippingDateAtShippingLocation

    public DateTime? initialDeliveryDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.DeliveryDateAtTransitLocation.initialDeliveryDateAtTransitLocation
    public DateTime? deliveryDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.DeliveryDateAtTransitLocation.deliveryDateAtTransitLocation

    public DateTime? initialShippingDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.ShippingDateAtTransitLocation.initialShippingDateAtTransitLocation
    public DateTime? shippingDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.ShippingDateAtTransitLocation.shippingDateAtTransitLocation

    public DateTime? initialDeliveryDateAtDeliveryLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.DeliveryDateAtDeliveryLocation.initialDeliveryDateAtDeliveryLocation
    public DateTime? deliveryDateAtDeliveryLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.DeliveryDateAtDeliveryLocation.deliveryDateAtDeliveryLocation

    public bool? inboundOrderPartialDeliveryAllowed { get; set; }

    public DateTime? updateDate { get; set; }

    public bool? sendlessType { get; set; }

    public IList<InboundOrderLine>? inboundOrderLines { get; set; }

    public string? KM_Key { get; set; }
    public int KM_Partition { get; set; }
    public long KM_Offset { get; set; }
    public DateTime KM_Timestamp { get; set; }
}
