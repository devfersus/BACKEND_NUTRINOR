using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class DetalleOrdenDespachoConfiguration : IEntityTypeConfiguration<DetalleOrdenDespacho>
{
    public void Configure(EntityTypeBuilder<DetalleOrdenDespacho> builder)
    {
        builder.ToTable("detalle_orden_despacho");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_despacho");

        builder.Property(d => d.IdOrdenDespacho)
               .HasColumnName("id_orden_despacho")
               .IsRequired();

        builder.Property(d => d.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(d => d.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(d => d.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.NumeroItem)
               .HasColumnName("numero_item")
               .IsRequired();

        builder.HasIndex(d => new { d.IdOrdenDespacho, d.NumeroItem })
               .IsUnique()
               .HasDatabaseName("uq_detalle_despacho");
    }
}
