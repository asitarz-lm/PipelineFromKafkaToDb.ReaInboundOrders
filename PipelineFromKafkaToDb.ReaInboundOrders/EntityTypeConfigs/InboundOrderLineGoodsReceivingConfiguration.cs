using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class InboundOrderLineGoodsReceivingConfiguration : IEntityTypeConfiguration<InboundOrderLineGoodsReceiving>
{
    public void Configure(EntityTypeBuilder<InboundOrderLineGoodsReceiving> entity)
    {
        entity.HasKey(e => e.id); //

        // Relacja 1:N ze zaktualizowaną klasą ReceivedQuantity
        entity.HasMany(e => e.receivedQuantity)
          .WithOne(e => e.inboundOrderLineGoodsReceiving)
          .HasForeignKey(e => e.inboundOrderLineGoodsReceivingId);
          //.OnDelete(DeleteBehavior.Cascade);  // (Włączanie kaskady odbywa się globalnie w DbContext)

        // Kody GLN - stała długość branżowa (bufor 20)
        entity.Property(e => e.shippingLocationGLN).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationGLN).HasMaxLength(20);

        // Krótkie kody logistyczne
        entity.Property(e => e.shippingLocationBusinessUnitIdentifier).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationBusinessUnitIdentifier).HasMaxLength(20);

        // Numery listów przewozowych / dokumentów dostawy mogą być nieco dłuższe
        entity.Property(e => e.deliveryNoteNumber).HasMaxLength(100);

        // Pozostałe identyfikatory (np. goodsReceivingIdentifier) otrzymają domyślne 50 znaków z globalnej pętli.
    }
}
