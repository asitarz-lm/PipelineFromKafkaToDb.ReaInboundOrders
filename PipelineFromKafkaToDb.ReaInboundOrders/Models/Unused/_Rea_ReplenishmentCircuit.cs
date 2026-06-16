using com.adeo.rea.external;

namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_ReplenishmentCircuit
{
    public int id { get; set; } // Auto-incremented primary key

    public ReplenishmentCircuitType replenishmentCircuitType { get; set; }
}
