using com.adeo.supply.inboundOrder.V2;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models;

public class ReceivedQuantity
{
    public int id { get; set; } // Auto-incremented primary key
    public int inboundOrderLineGoodsReceivingId { get; set; } // Foreign key

    public string? inboundOrderLineGoodsReceivingEventIdentifier { get; set; }

    public double receivedQuantity { get; set; }

    public ReceivedProductQualification receivedProductQualification { get; set; }

    public DateTime? inboundOrderLineGoodsReceivingCompletionDate { get; set; }

    public string? logisticZoneIdentifier { get; set; }

    public string? buildingIdentifier { get; set; }


    public InboundOrderLineGoodsReceiving? inboundOrderLineGoodsReceiving { get; set; } // Navigation property
}
