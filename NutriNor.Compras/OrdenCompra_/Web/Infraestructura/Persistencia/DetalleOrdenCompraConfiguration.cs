using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.OrdenCompra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.OrdenCompra_.Web.Infraestructura.Persistencia;

public class DetalleOrdenCompraConfiguration : IEntityTypeConfiguration<DetalleOrdenCompra>
{
    public void Configure(EntityTypeBuilder<DetalleOrdenCompra> builder)
    {
        builder.ToTable("detalle_orden_compra");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_orden_compra")
               .ValueGeneratedOnAdd();

        builder.Property(d => d.IdOrdenCompra)
               .HasColumnName("id_orden_compra")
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

        builder.Property(d => d.Importe)
               .HasColumnName("importe")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.TipoIgv)
               .HasColumnName("tipo_igv")
               .HasMaxLength(9)
               .IsRequired();

        builder.Property(d => d.ValorCompra)
               .HasColumnName("valor_compra")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.Impuesto)
               .HasColumnName("impuesto")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.PrecioUnitario)
               .HasColumnName("precio_unitario")
               .HasColumnType("numeric(14,6)")
               .IsRequired();

        builder.Property(d => d.FechaVencimiento)
               .HasColumnName("fecha_vencimiento");

        builder.Property(d => d.CodigoLote)
               .HasColumnName("codigo_lote")
               .HasMaxLength(40);

        builder.HasOne(d => d.OrdenCompraNav)
               .WithMany()
               .HasForeignKey(d => d.IdOrdenCompra);
    }
}
