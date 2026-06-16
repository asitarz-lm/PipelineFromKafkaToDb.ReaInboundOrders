using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;

namespace PipelineFromKafkaToDb.ReaInboundOrders.EntityTypeConfigs;

public class InboundOrderLineShipmentLoadingConfiguration : IEntityTypeConfiguration<InboundOrderLineShipmentLoading>
{
    public void Configure(EntityTypeBuilder<InboundOrderLineShipmentLoading> entity)
    {
        entity.HasKey(e => e.id);

        // Kody GLN - stała długość branżowa (bufor 20)
        entity.Property(e => e.shippingLocationGLN).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationGLN).HasMaxLength(20);

        // Krótkie kody logistyczne
        entity.Property(e => e.shippingLocationBusinessUnitIdentifier).HasMaxLength(20);
        entity.Property(e => e.deliveryLocationBusinessUnitIdentifier).HasMaxLength(20);

        // Identyfikatory jednostek wysyłkowych (ShipUnit) mogą być czasami długimi GUID-ami
        entity.Property(e => e.shipmentLoadingShipUnitIdentifier).HasMaxLength(100);
    }
}
