using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class AdditionalDescriptionConfiguration : IEntityTypeConfiguration<AdditionalDescription>
{
    public void Configure(EntityTypeBuilder<AdditionalDescription> entity)
    {
        entity.HasKey(e => e.id); //

        // Relacja do InboundOrderLine jest już skonfigurowana z drugiej strony, 
        // ale można (choć nie trzeba) ją powtórzyć dla spójności. Pomińmy to, by zachować czystość.

        // To jest pole opisowe, więc dajemy dużo miejsca i włączamy polskie znaki (Unicode)
        entity.Property(e => e.additionalDescription)
               .HasMaxLength(1000)
               .IsUnicode(true);
    }
}
