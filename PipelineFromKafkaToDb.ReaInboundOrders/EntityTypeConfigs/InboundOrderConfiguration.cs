using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class InboundOrderConfiguration : IEntityTypeConfiguration<InboundOrder>
{
    public void Configure(EntityTypeBuilder<InboundOrder> entity)
    {
        // ==========================================
        // 1. KLUCZE I RELACJE
        // ==========================================
        entity.HasKey(e => e.id);

        // Relacja 1:N z liniami zamówienia
        entity.HasMany(e => e.inboundOrderLines)
              .WithOne(e => e.inboundOrder)
              .HasForeignKey(e => e.inboundOrderId);
              //.OnDelete(DeleteBehavior.Cascade);  // (Włączanie kaskady odbywa się globalnie w DbContext)

        // ==========================================
        // 2. SPECYFICZNE LIMITY ZNAKÓW
        // (To co tu się wpisze, nadpisze globalne ustawienie 50 znaków)
        // ==========================================

        // Długie identyfikatory
        entity.Property(e => e.requestIdentifier).HasMaxLength(100);
        entity.Property(e => e.replenishmentRequestIdentifier).HasMaxLength(100);
        entity.Property(e => e.userIdentifier).HasMaxLength(100);

        // Kody GLN - stała długość branżowa, zostawiamy bufor (20)
        entity.Property(e => e.shippingLocationGLN).HasMaxLength(20);
        entity.Property(e => e.transitLocationGLN).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationGLN).HasMaxLength(20);
        entity.Property(e => e.invoicingLocationGLN).HasMaxLength(20);

        // Krótkie kody logistyczne
        entity.Property(e => e.incotermCode).HasMaxLength(5);
        entity.Property(e => e.incotermLocation).HasMaxLength(10);
        entity.Property(e => e.shippingLocationBusinessUnitIdentifier).HasMaxLength(20);
        entity.Property(e => e.transitLocationBusinessUnitIdentifier).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationBusinessUnitIdentifier).HasMaxLength(20);
        entity.Property(e => e.invoicingLocationBusinessUnitIdentifier).HasMaxLength(20);

        // Pola otwarte (opisowe) - tu chcemy mieć więcej miejsca i wspierać Unicode (polskie znaki)
        entity.Property(e => e.comment)
               .HasMaxLength(500)
               .IsUnicode(true);

        entity.Property(e => e.cancellationReasonDesignation)
               .HasMaxLength(255)
               .IsUnicode(true);
    }
}
