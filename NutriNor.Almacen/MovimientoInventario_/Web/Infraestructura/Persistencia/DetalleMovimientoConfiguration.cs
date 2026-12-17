using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.MovimientoInventario_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.MovimientoInventario_.Web.Infraestructura.Persistencia;

public class DetalleMovimientoConfiguration : IEntityTypeConfiguration<DetalleMovimiento>
{
    public void Configure(EntityTypeBuilder<DetalleMovimiento> builder)
    {
        builder.ToTable("detalle_movimiento");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_movimiento");

        builder.Property(d => d.IdMovimiento)
               .HasColumnName("id_movimiento")
               .IsRequired();

        builder.Property(d => d.NumeroItem)
               .HasColumnName("numero_item")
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

        builder.Property(d => d.CantidadBase)
               .HasColumnName("cantidad_base")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.CostoUnitario)
               .HasColumnName("costo_unitario")
               .HasColumnType("numeric(14,6)")
               .IsRequired();

        builder.Property(d => d.IdProductoLote)
               .HasColumnName("id_producto_lote");

        builder.HasIndex(d => new { d.IdMovimiento, d.NumeroItem })
               .IsUnique()
               .HasDatabaseName("uq_detalle_movimiento");

        builder.HasOne(d => d.MovimientoNav)
               .WithMany()
               .HasForeignKey(d => d.IdMovimiento);
    }
}
