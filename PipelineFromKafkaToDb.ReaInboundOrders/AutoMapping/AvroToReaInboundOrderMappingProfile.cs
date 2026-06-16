using AutoMapper;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenApproved.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenCancelled.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenClosed.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenReceived.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithAmendedPurchaseOrder.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithGoodsReceiving.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithShipmentLoading.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithStockReservation.V2;
using com.adeo.supply.inboundOrder.V2;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;
using System.ComponentModel;
using System.Reflection;

namespace PipelineFromKafkaToDb.ReaInboundOrders.AutoMapping;

public class AvroToReaInboundOrderMappingProfile : Profile
{
    public AvroToReaInboundOrderMappingProfile()
    {
        #region Create order maps

            #region InboundOrderApproved

            CreateMap<InboundOrderApproved, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.replenishmentRequestIdentifier, opt => opt.MapFrom(src => src.replenishmentRequest.replenishmentRequestIdentifier))
                .ForMember(dest => dest.replenishmentRequestType,       opt => opt.MapFrom(src => src.replenishmentRequest.replenishmentRequestType))
                .ForMember(dest => dest.containerNumber,                opt => opt.MapFrom(src => src.replenishmentRequest.containerNumber))

                .ForMember(dest => dest.supplyChainCircuitType, opt => opt.MapFrom(src => src.supplyChainCircuit.supplyChainCircuitType))

                .ForMember(dest => dest.userIdentifier, opt => opt.MapFrom(src => src.creationUserIdentifier.technicalAccountIdentifier))

                .ForMember(dest => dest.incotermCode,                          opt => opt.MapFrom(src => src.inboundOrderIncoterm.incotermCode))
                .ForMember(dest => dest.incotermLocation,                      opt => opt.MapFrom(src => src.inboundOrderIncoterm.incotermLocation))
                .ForMember(dest => dest.initialDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderIncoterm.initialDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.deliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderIncoterm.deliveryDateAtIncotermLocation))
                
                .ForMember(dest => dest.replenishmentCircuitType, opt => opt.MapFrom(src => src.replenishmentCircuit.replenishmentCircuitType))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))

                .ForMember(dest => dest.initialShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.initialShippingDateAtShippingLocation))
                .ForMember(dest => dest.shippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.shippingDateAtShippingLocation))

                .ForMember(dest => dest.initialDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.initialDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.deliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.deliveryDateAtTransitLocation))

                .ForMember(dest => dest.initialShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.initialShippingDateAtTransitLocation))
                .ForMember(dest => dest.shippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.shippingDateAtTransitLocation))

                .ForMember(dest => dest.initialDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.initialDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.deliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.deliveryDateAtDeliveryLocation))
            ;

            #endregion

            #region InboundOrderCancelled

            CreateMap<InboundOrderCancelled, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.userIdentifier, opt => opt.MapFrom(src => src.cancellationUserIdentifier.technicalAccountIdentifier))

                .ForMember(dest => dest.cancellationReasonCode,        opt => opt.MapFrom(src => src.cancellationReason.code))
                .ForMember(dest => dest.cancellationReasonDesignation, opt => opt.MapFrom(src => src.cancellationReason.designation))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))
            ;
        
            #endregion

            #region InboundOrderClosed

            CreateMap<InboundOrderClosed, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))
            ;
        
            #endregion

            #region InboundOrderReceived

            CreateMap<InboundOrderReceived, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))
            ;
            
            #endregion

            #region InboundOrderUpdatedWithAmendedPurchaseOrder

            CreateMap<InboundOrderUpdatedWithAmendedPurchaseOrder, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.incotermCode,                          opt => opt.MapFrom(src => src.inboundOrderIncoterm.incotermCode))
                .ForMember(dest => dest.incotermLocation,                      opt => opt.MapFrom(src => src.inboundOrderIncoterm.incotermLocation))
                .ForMember(dest => dest.initialDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderIncoterm.initialDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.deliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderIncoterm.deliveryDateAtIncotermLocation))
                
                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))

                .ForMember(dest => dest.initialShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.initialShippingDateAtShippingLocation))
                .ForMember(dest => dest.shippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.shippingDateAtShippingLocation))

                .ForMember(dest => dest.initialDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.initialDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.deliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.deliveryDateAtTransitLocation))

                .ForMember(dest => dest.initialShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.initialShippingDateAtTransitLocation))
                .ForMember(dest => dest.shippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.shippingDateAtTransitLocation))

                .ForMember(dest => dest.initialDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.initialDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.deliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.deliveryDateAtDeliveryLocation))
            ;
            
            #endregion

            #region InboundOrderUpdatedWithGoodsReceiving
        
            CreateMap<InboundOrderUpdatedWithGoodsReceiving, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))

                .ForMember(dest => dest.initialShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.initialShippingDateAtShippingLocation))
                .ForMember(dest => dest.shippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.shippingDateAtShippingLocation))

                .ForMember(dest => dest.initialDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.initialDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.deliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.deliveryDateAtTransitLocation))

                .ForMember(dest => dest.initialShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.initialShippingDateAtTransitLocation))
                .ForMember(dest => dest.shippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.shippingDateAtTransitLocation))

                .ForMember(dest => dest.initialDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.initialDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.deliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.deliveryDateAtDeliveryLocation))
            ;

            #endregion
        
            #region InboundOrderUpdatedWithShipmentLoading
        
            CreateMap<InboundOrderUpdatedWithShipmentLoading, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))

                .ForMember(dest => dest.invoicingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.invoicingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.invoicingLocationIdentifier,             opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationIdentifier))
                //.ForMember(dest => dest.invoicingLocationGLN,                  opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationGLN))
                .ForMember(dest => dest.invoicingLocationType,                   opt => opt.MapFrom(src => src.invoicingLocation.invoicingLocationType))

                .ForMember(dest => dest.initialShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.initialShippingDateAtShippingLocation))
                .ForMember(dest => dest.shippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.shippingDateAtShippingLocation.shippingDateAtShippingLocation))

                .ForMember(dest => dest.initialDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.initialDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.deliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.deliveryDateAtTransitLocation.deliveryDateAtTransitLocation))

                .ForMember(dest => dest.initialShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.initialShippingDateAtTransitLocation))
                .ForMember(dest => dest.shippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.shippingDateAtTransitLocation.shippingDateAtTransitLocation))

                .ForMember(dest => dest.initialDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.initialDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.deliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.deliveryDateAtDeliveryLocation.deliveryDateAtDeliveryLocation))
            ;

            #endregion
        
            #region InboundOrderUpdatedWithStockReservation
        
            CreateMap<InboundOrderUpdatedWithStockReservation, InboundOrder>()
                .ForMember(dest => dest.inboundOrderEventType, opt => opt.MapFrom(src => GetTypeDescription(src)))

                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.transitLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.transitLocation.businessUnitIdentifier))
                .ForMember(dest => dest.transitLocationIdentifier,             opt => opt.MapFrom(src => src.transitLocation.transitLocationIdentifier))
                .ForMember(dest => dest.transitLocationGLN,                    opt => opt.MapFrom(src => src.transitLocation.transitLocationGLN))
                .ForMember(dest => dest.transitLocationType,                   opt => opt.MapFrom(src => src.transitLocation.transitLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))
            ;

            #endregion
        
        #endregion

        #region Create order line maps

            #region inboundOrderHasBeenApproved.V2.InboundOrderLine

            CreateMap<com.adeo.supply.inboundOrder.inboundOrderHasBeenApproved.V2.InboundOrderLine, Models.InboundOrderLine>()
                .ForMember(dest => dest.productReferenceBU,     opt => opt.MapFrom(src => src.productIdentifiers.productReferenceBU))
                .ForMember(dest => dest.productReferenceADEO,   opt => opt.MapFrom(src => src.productIdentifiers.productReferenceADEO))
                .ForMember(dest => dest.productGTIN,            opt => opt.MapFrom(src => src.productIdentifiers.productGTIN))

                .ForMember(dest => dest.initialGrossProductQuantity,              opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialGrossProductQuantity))
                .ForMember(dest => dest.initialProductQuantity,                   opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialProductQuantity))
                .ForMember(dest => dest.productQuantity,                          opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantity))
                .ForMember(dest => dest.productQuantityAssignedOnShipmentLoading, opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading))
                .ForMember(dest => dest.productQuantityAlreadyShipped,            opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyShipped))
                .ForMember(dest => dest.remainingProductQuantityToShip,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToShip))
                .ForMember(dest => dest.productQuantityAlreadyReceived,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyReceived))
                .ForMember(dest => dest.remainingProductQuantityToReceive,        opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToReceive))

                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.initialInboundOrderLineShippingDateAtShippingLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.inboundOrderLineShippingDateAtShippingLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.initialInboundOrderLineDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.inboundOrderLineDeliveryDateAtIncotermLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.initialInboundOrderLineDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.inboundOrderLineDeliveryDateAtTransitLocation))
                
                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.initialInboundOrderLineShippingDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.inboundOrderLineShippingDateAtTransitLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.initialInboundOrderLineDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.inboundOrderLineDeliveryDateAtDeliveryLocation))

                .ForMember(dest => dest.initialProductOuter,             opt => opt.MapFrom(src => src.packaging.initialProductOuter))
                .ForMember(dest => dest.initialProductPackaging,         opt => opt.MapFrom(src => src.packaging.initialProductPackaging))
                .ForMember(dest => dest.initialProductPackagingQuantity, opt => opt.MapFrom(src => src.packaging.initialProductPackagingQuantity))
                .ForMember(dest => dest.productOuter,                    opt => opt.MapFrom(src => src.packaging.productOuter))
                .ForMember(dest => dest.productPackaging,                opt => opt.MapFrom(src => src.packaging.productPackaging))
                .ForMember(dest => dest.productPackagingQuantity,        opt => opt.MapFrom(src => src.packaging.productPackagingQuantity))
            ;
        
            CreateMap<com.adeo.supply.inboundOrder.V2.AdditionalDescription, Models.AdditionalDescription>();
        
            #endregion
        
            #region inboundOrderHasBeenUpdatedWithAmendedPurchaseOrder.V2.InboundOrderLine

            CreateMap<com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithAmendedPurchaseOrder.V2.InboundOrderLine, Models.InboundOrderLine>()
                .ForMember(dest => dest.productReferenceBU,     opt => opt.MapFrom(src => src.productIdentifiers.productReferenceBU))
                .ForMember(dest => dest.productReferenceADEO,   opt => opt.MapFrom(src => src.productIdentifiers.productReferenceADEO))
                .ForMember(dest => dest.productGTIN,            opt => opt.MapFrom(src => src.productIdentifiers.productGTIN))

                .ForMember(dest => dest.initialGrossProductQuantity,              opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialGrossProductQuantity))
                .ForMember(dest => dest.initialProductQuantity,                   opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialProductQuantity))
                .ForMember(dest => dest.productQuantity,                          opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantity))
                .ForMember(dest => dest.productQuantityAssignedOnShipmentLoading, opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading))
                .ForMember(dest => dest.productQuantityAlreadyShipped,            opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyShipped))
                .ForMember(dest => dest.remainingProductQuantityToShip,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToShip))
                .ForMember(dest => dest.productQuantityAlreadyReceived,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyReceived))
                .ForMember(dest => dest.remainingProductQuantityToReceive,        opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToReceive))

                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.initialInboundOrderLineShippingDateAtShippingLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.inboundOrderLineShippingDateAtShippingLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.initialInboundOrderLineDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.inboundOrderLineDeliveryDateAtIncotermLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.initialInboundOrderLineDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.inboundOrderLineDeliveryDateAtTransitLocation))
                
                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.initialInboundOrderLineShippingDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.inboundOrderLineShippingDateAtTransitLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.initialInboundOrderLineDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.inboundOrderLineDeliveryDateAtDeliveryLocation))

                .ForMember(dest => dest.userIdentifier, opt => opt.MapFrom(src => src.inboundOrderLineUpdateUserIdentifier.technicalAccountIdentifier))

                .ForMember(dest => dest.initialProductOuter,             opt => opt.MapFrom(src => src.packaging.initialProductOuter))
                .ForMember(dest => dest.initialProductPackaging,         opt => opt.MapFrom(src => src.packaging.initialProductPackaging))
                .ForMember(dest => dest.initialProductPackagingQuantity, opt => opt.MapFrom(src => src.packaging.initialProductPackagingQuantity))
                .ForMember(dest => dest.productOuter,                    opt => opt.MapFrom(src => src.packaging.productOuter))
                .ForMember(dest => dest.productPackaging,                opt => opt.MapFrom(src => src.packaging.productPackaging))
                .ForMember(dest => dest.productPackagingQuantity,        opt => opt.MapFrom(src => src.packaging.productPackagingQuantity))
            ;
        
            CreateMap<com.adeo.supply.inboundOrder.V2.ReceivedQuantity, Models.ReceivedQuantity>();

        #endregion

            #region inboundOrderHasBeenUpdatedWithGoodsReceiving.V2.InboundOrderLine
        
            CreateMap<com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithGoodsReceiving.V2.InboundOrderLine, Models.InboundOrderLine>()
                .ForMember(dest => dest.productReferenceBU,     opt => opt.MapFrom(src => src.productIdentifiers.productReferenceBU))
                .ForMember(dest => dest.productReferenceADEO,   opt => opt.MapFrom(src => src.productIdentifiers.productReferenceADEO))
                .ForMember(dest => dest.productGTIN,            opt => opt.MapFrom(src => src.productIdentifiers.productGTIN))

                .ForMember(dest => dest.initialGrossProductQuantity,              opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialGrossProductQuantity))
                .ForMember(dest => dest.initialProductQuantity,                   opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialProductQuantity))
                .ForMember(dest => dest.productQuantity,                          opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantity))
                .ForMember(dest => dest.productQuantityAssignedOnShipmentLoading, opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading))
                .ForMember(dest => dest.productQuantityAlreadyShipped,            opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyShipped))
                .ForMember(dest => dest.remainingProductQuantityToShip,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToShip))
                .ForMember(dest => dest.productQuantityAlreadyReceived,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyReceived))
                .ForMember(dest => dest.remainingProductQuantityToReceive,        opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToReceive))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.initialInboundOrderLineDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.inboundOrderLineDeliveryDateAtIncotermLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.initialInboundOrderLineDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.inboundOrderLineDeliveryDateAtTransitLocation))
                
                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.initialInboundOrderLineShippingDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.inboundOrderLineShippingDateAtTransitLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.initialInboundOrderLineDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.inboundOrderLineDeliveryDateAtDeliveryLocation))
            ;
        
            CreateMap<com.adeo.supply.inboundOrder.V2.InboundOrderLineGoodsReceiving, Models.InboundOrderLineGoodsReceiving>()
                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,        opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,       opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))
            ;

        #endregion
        
            #region inboundOrderHasBeenUpdatedWithShipmentLoading.V2.InboundOrderLine

            CreateMap<com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithShipmentLoading.V2.InboundOrderLine, Models.InboundOrderLine>()
                .ForMember(dest => dest.productReferenceBU,     opt => opt.MapFrom(src => src.productIdentifiers.productReferenceBU))
                .ForMember(dest => dest.productReferenceADEO,   opt => opt.MapFrom(src => src.productIdentifiers.productReferenceADEO))
                .ForMember(dest => dest.productGTIN,            opt => opt.MapFrom(src => src.productIdentifiers.productGTIN))

                .ForMember(dest => dest.initialGrossProductQuantity,              opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialGrossProductQuantity))
                .ForMember(dest => dest.initialProductQuantity,                   opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialProductQuantity))
                .ForMember(dest => dest.productQuantity,                          opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantity))
                .ForMember(dest => dest.productQuantityAssignedOnShipmentLoading, opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading))
                .ForMember(dest => dest.productQuantityAlreadyShipped,            opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyShipped))
                .ForMember(dest => dest.remainingProductQuantityToShip,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToShip))
                .ForMember(dest => dest.productQuantityAlreadyReceived,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyReceived))
                .ForMember(dest => dest.remainingProductQuantityToReceive,        opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToReceive))

                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtShippingLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.initialInboundOrderLineShippingDateAtShippingLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtShippingLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtShippingLocation.inboundOrderLineShippingDateAtShippingLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtIncotermLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.initialInboundOrderLineDeliveryDateAtIncotermLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtIncotermLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtIncotermLocation.inboundOrderLineDeliveryDateAtIncotermLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.initialInboundOrderLineDeliveryDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtTransitLocation.inboundOrderLineDeliveryDateAtTransitLocation))
                
                .ForMember(dest => dest.initialInboundOrderLineShippingDateAtTransitLocation, opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.initialInboundOrderLineShippingDateAtTransitLocation))
                .ForMember(dest => dest.inboundOrderLineShippingDateAtTransitLocation,        opt => opt.MapFrom(src => src.inboundOrderLineShippingDateAtTransitLocation.inboundOrderLineShippingDateAtTransitLocation))

                .ForMember(dest => dest.initialInboundOrderLineDeliveryDateAtDeliveryLocation, opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.initialInboundOrderLineDeliveryDateAtDeliveryLocation))
                .ForMember(dest => dest.inboundOrderLineDeliveryDateAtDeliveryLocation,        opt => opt.MapFrom(src => src.inboundOrderLineDeliveryDateAtDeliveryLocation.inboundOrderLineDeliveryDateAtDeliveryLocation))
            ;
        
            CreateMap<com.adeo.supply.inboundOrder.V2.InboundOrderLineShipmentLoading, Models.InboundOrderLineShipmentLoading>()
                .ForMember(dest => dest.shippingLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.shippingLocation.businessUnitIdentifier))
                .ForMember(dest => dest.shippingLocationIdentifier,             opt => opt.MapFrom(src => src.shippingLocation.shippingLocationIdentifier))
                .ForMember(dest => dest.shippingLocationGLN,                    opt => opt.MapFrom(src => src.shippingLocation.shippingLocationGLN))
                .ForMember(dest => dest.shippingLocationType,                   opt => opt.MapFrom(src => src.shippingLocation.shippingLocationType))

                .ForMember(dest => dest.deliveryLocationBusinessUnitIdentifier, opt => opt.MapFrom(src => src.deliveryLocation.businessUnitIdentifier))
                .ForMember(dest => dest.deliveryLocationIdentifier,             opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationIdentifier))
                .ForMember(dest => dest.deliveryLocationGLN,                    opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationGLN))
                .ForMember(dest => dest.deliveryLocationType,                   opt => opt.MapFrom(src => src.deliveryLocation.deliveryLocationType))
            ;
        
            #endregion
        
            #region inboundOrderHasBeenUpdatedWithStockReservation.V2.InboundOrderLine

            CreateMap<com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithStockReservation.V2.InboundOrderLine, Models.InboundOrderLine>()
                .ForMember(dest => dest.productReferenceBU,     opt => opt.MapFrom(src => src.productIdentifiers.productReferenceBU))
                .ForMember(dest => dest.productReferenceADEO,   opt => opt.MapFrom(src => src.productIdentifiers.productReferenceADEO))
                .ForMember(dest => dest.productGTIN,            opt => opt.MapFrom(src => src.productIdentifiers.productGTIN))

                .ForMember(dest => dest.initialGrossProductQuantity,              opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialGrossProductQuantity))
                .ForMember(dest => dest.initialProductQuantity,                   opt => opt.MapFrom(src => src.inboundOrderLineQuantity.initialProductQuantity))
                .ForMember(dest => dest.productQuantity,                          opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantity))
                .ForMember(dest => dest.productQuantityAssignedOnShipmentLoading, opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAssignedOnShipmentLoading))
                .ForMember(dest => dest.productQuantityAlreadyShipped,            opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyShipped))
                .ForMember(dest => dest.remainingProductQuantityToShip,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToShip))
                .ForMember(dest => dest.productQuantityAlreadyReceived,           opt => opt.MapFrom(src => src.inboundOrderLineQuantity.productQuantityAlreadyReceived))
                .ForMember(dest => dest.remainingProductQuantityToReceive,        opt => opt.MapFrom(src => src.inboundOrderLineQuantity.remainingProductQuantityToReceive))
            ;
        
            #endregion
        
        #endregion
    }

    /// <summary>
    /// Extracts the class <see cref="DescriptionAttribute"/> value or falls back to the class name.
    /// </summary>
    private string? GetTypeDescription(object obj)
    {
        if (obj == null) return null;

        Type type = obj.GetType();
        var attribute = type.GetCustomAttribute<DescriptionAttribute>();
        return attribute != null ? attribute.Description : type.Name; // Default to class name if no description
    }
}
