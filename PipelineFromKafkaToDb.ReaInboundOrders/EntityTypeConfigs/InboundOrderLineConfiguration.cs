using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class InboundOrderLineConfiguration : IEntityTypeConfiguration<InboundOrderLine>
{
    public void Configure(EntityTypeBuilder<InboundOrderLine> entity)
    {
        // ==========================================
        // 1. KLUCZE I RELACJE
        // ==========================================
        entity.HasKey(e => e.id);

        // Relacja: InboundOrderLine (1) -> (N) AdditionalDescription
        entity.HasMany(e => e.additionalDescriptions)
              .WithOne(e => e.inboundOrderLine)
              .HasForeignKey(e => e.inboundOrderLineId);
              //.OnDelete(DeleteBehavior.Cascade);  // (Włączanie kaskady odbywa się globalnie w DbContext)

        // Relacja: InboundOrderLine (1) -> (N) InboundOrderLineGoodsReceiving
        entity.HasMany(e => e.inboundOrderLineGoodsReceiving)
              .WithOne(e => e.inboundOrderLine)
              .HasForeignKey(e => e.inboundOrderLineId);
              //.OnDelete(DeleteBehavior.Cascade);  // (Włączanie kaskady odbywa się globalnie w DbContext)

        // Relacja: InboundOrderLine (1) -> (N) InboundOrderLineShipmentLoading
        entity.HasMany(e => e.inboundOrderLineShipmentLoading)
              .WithOne(e => e.inboundOrderLine)
              .HasForeignKey(e => e.inboundOrderLineId);
        //.OnDelete(DeleteBehavior.Cascade);  // (Włączanie kaskady odbywa się globalnie w DbContext)

        // ==========================================
        // 2. SPECYFICZNE LIMITY ZNAKÓW
        // ==========================================

        // Długie identyfikatory systemowe
        entity.Property(e => e.replenishmentRequestIdentifier).HasMaxLength(100);
        entity.Property(e => e.userIdentifier).HasMaxLength(100);
        entity.Property(e => e.inboundOrderLineOwnerIdentifier).HasMaxLength(100);

        // Kod kreskowy GTIN (maksymalnie 14 cyfr, więc 20 jest idealne)
        entity.Property(e => e.productGTIN).HasMaxLength(20);

        // Konfiguracja kolekcji typów prostych:
        // W przypadku wersji EF starszej niż 8 konieczne będzie dodanie konwertera (ValueConverter).
        // EF Core 8+ obsługuje już Primitive Collection i automatycznie mapuje IList<string> do JSON bez limitu obcięcia.
        // Pole `stockReservationIdentifiers` (IList<string>) zatem celowo pomijamy.
    }
}
