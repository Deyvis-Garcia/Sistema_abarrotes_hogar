using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AbarrotesHogar.Models;

namespace AbarrotesHogar.Data.Configurations;
public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.HasKey(v => v.Id_detalle_venta);
        builder.Property(v => v.Id_detalle_venta).UseIdentityColumn(seed: 1, increment: 1);
        builder.Property(v => v.Precio_unitario).IsRequired().HasColumnType("decimal(10,2)");
        builder.Property(v => v.Subtotal).IsRequired().HasColumnType("decimal(10,2)");
        builder.HasOne(v => v.Venta).WithMany(v => v.DetallesVenta).HasForeignKey(v => v.Id_venta).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(v => v.Producto).WithMany().HasForeignKey(v => v.Id_producto).OnDelete(DeleteBehavior.Restrict);
    }
}