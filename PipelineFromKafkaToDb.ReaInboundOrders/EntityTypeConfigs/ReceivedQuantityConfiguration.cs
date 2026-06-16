using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class ReceivedQuantityConfiguration : IEntityTypeConfiguration<ReceivedQuantity>
{
    public void Configure(EntityTypeBuilder<ReceivedQuantity> entity)
    {
        entity.HasKey(e => e.id);

        // Identyfikatory zdarzeń (EventIdentifier) często pochodzą z systemów kolejkowych i bywają GUID-ami
        entity.Property(e => e.inboundOrderLineGoodsReceivingEventIdentifier).HasMaxLength(100);

        // Zmienne logisticZoneIdentifier oraz buildingIdentifier dostaną domyślnie 50 znaków z globalnej pętli.
    }
}
