using com.adeo.supply.inboundOrder.V2;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class InboundOrderLine
{
    public int id { get; set; } // Auto-incremented primary key
    public int inboundOrderId { get; set; } // Foreign key

    public string? inboundOrderLineIdentifier { get; set; }

    public string? productReferenceBU { get; set; } // Mapped from  com.adeo.rea.external.Product.productReferenceBU
    public string? productReferenceADEO { get; set; } // Mapped from  com.adeo.rea.external.Product.productReferenceADEO
    public string? productGTIN { get; set; } // Mapped from  com.adeo.rea.external.Product.productGTIN

    public string? inboundOrderLineProductConsumerUnit { get; set; }

    public double? initialGrossProductQuantity { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.initialGrossProductQuantity
    public double initialProductQuantity { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.initialProductQuantity
    public double? productQuantity { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.productQuantity
    public double? productQuantityAssignedOnShipmentLoading { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading
    public double? productQuantityAlreadyShipped { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.productQuantityAlreadyShipped
    public double? remainingProductQuantityToShip { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.remainingProductQuantityToShip
    public double? productQuantityAlreadyReceived { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.productQuantityAlreadyReceived
    public double? remainingProductQuantityToReceive { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineQuantity.remainingProductQuantityToReceive

    public DateTime initialInboundOrderLineShippingDateAtShippingLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineShippingDateAtShippingLocation.initialInboundOrderLineShippingDateAtShippingLocation
    public DateTime? inboundOrderLineShippingDateAtShippingLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineShippingDateAtShippingLocation.inboundOrderLineShippingDateAtShippingLocation

    public DateTime initialInboundOrderLineDeliveryDateAtIncotermLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtIncotermLocation.initialInboundOrderLineDeliveryDateAtIncotermLocation
    public DateTime? inboundOrderLineDeliveryDateAtIncotermLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtIncotermLocation.inboundOrderLineDeliveryDateAtIncotermLocation

    public DateTime initialInboundOrderLineDeliveryDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtTransitLocation.initialInboundOrderLineDeliveryDateAtTransitLocation
    public DateTime? inboundOrderLineDeliveryDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtTransitLocation.inboundOrderLineDeliveryDateAtTransitLocation

    public DateTime initialInboundOrderLineShippingDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineShippingDateAtTransitLocation.initialInboundOrderLineShippingDateAtTransitLocation
    public DateTime? inboundOrderLineShippingDateAtTransitLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineShippingDateAtTransitLocation.inboundOrderLineShippingDateAtTransitLocation

    public DateTime initialInboundOrderLineDeliveryDateAtDeliveryLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtDeliveryLocation.initialInboundOrderLineDeliveryDateAtDeliveryLocation
    public DateTime? inboundOrderLineDeliveryDateAtDeliveryLocation { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineDeliveryDateAtDeliveryLocation.inboundOrderLineDeliveryDateAtDeliveryLocation

    public string? replenishmentRequestIdentifier { get; set; }

    public DateTime? updateDate { get; set; }

    public string? userIdentifier { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.UserIdentifier.technicalAccountIdentifier

    public double? initialProductOuter { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.initialProductOuter
    public string? initialProductPackaging { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.initialProductPackaging
    public int? initialProductPackagingQuantity { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.initialProductPackagingQuantity
    public double? productOuter { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.productOuter
    public string? productPackaging { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.productPackaging
    public int? productPackagingQuantity { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.Packaging.productPackagingQuantity

    public IList<AdditionalDescription>? additionalDescriptions { get; set; } // Mapped from  IList<com.adeo.supply.inboundOrder.V2.AdditionalDescription>

    public IList<InboundOrderLineGoodsReceiving>? inboundOrderLineGoodsReceiving { get; set; }

    public IList<InboundOrderLineShipmentLoading>? inboundOrderLineShipmentLoading { get; set; }

    public IList<string>? stockReservationIdentifiers { get; set; }

    public OwnerType? inboundOrderLineOwnerType { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineOwner.inboundOrderLineOwnerType
    public string? inboundOrderLineOwnerIdentifier { get; set; } // Mapped from  com.adeo.supply.inboundOrder.V2.InboundOrderLineOwner.inboundOrderLineOwnerIdentifier

    public InboundOrder? inboundOrder { get; set; } // Navigation property
}
