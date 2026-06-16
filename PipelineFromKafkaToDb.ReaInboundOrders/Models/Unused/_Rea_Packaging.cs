namespace PipelineFromKafkaToDb.ReaInboundOrders.Models.Unused;

public class _Rea_Packaging
{
    public int id { get; set; } // Auto-incremented primary key

    public double? initialProductOuter { get; set; }
    public string? initialProductPackaging { get; set; }
    public int? initialProductPackagingQuantity { get; set; }
    public double? productOuter { get; set; }
    public string? productPackaging { get; set; }
    public int? productPackagingQuantity { get; set; }
}
