namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _InboundOrderLineQuantity
{
    public int id { get; set; } // Auto-incremented primary key

    public double? initialGrossProductQuantity { get; set; }
    public double initialProductQuantity { get; set; }
    public double? productQuantity { get; set; }
    public double? productQuantityAssignedOnShipmentLoading { get; set; }
    public double? productQuantityAlreadyShipped { get; set; }
    public double? remainingProductQuantityToShip { get; set; }
    public double? productQuantityAlreadyReceived { get; set; }
    public double? remainingProductQuantityToReceive { get; set; }
}
