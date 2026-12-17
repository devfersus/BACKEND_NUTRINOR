using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Persistencia;

public class DetalleCompraConfiguration : IEntityTypeConfiguration<DetalleCompra>
{
    public void Configure(EntityTypeBuilder<DetalleCompra> builder)
    {
        builder.ToTable("detalle_compra");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_compra")
               .ValueGeneratedOnAdd();

        builder.Property(d => d.IdCompra)
               .HasColumnName("id_compra")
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

        builder.Property(d => d.Gasto)
               .HasColumnName("gasto")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.CostoUnitario)
               .HasColumnName("costo_unitario")
               .HasColumnType("numeric(14,6)")
               .IsRequired();

        builder.Property(d => d.EsRegalo)
               .HasColumnName("es_regalo")
               .IsRequired();

        builder.Property(d => d.CodigoLote)
               .HasColumnName("codigo_lote")
               .HasMaxLength(40);

        builder.Property(d => d.FechaVencimiento)
               .HasColumnName("fecha_vencimiento");

        builder.Property(d => d.IdProductoLote)
               .HasColumnName("id_producto_lote");

        builder.Property(d => d.PrecioVenta)
               .HasColumnName("precio_venta")
               .HasColumnType("numeric(12,4)");

        builder.Property(d => d.PorcentajeIncremento)
               .HasColumnName("porcentaje_incremento")
               .HasColumnType("numeric(8,4)");

        builder.HasMany(d => d.PreciosUnidad)
               .WithOne(pu => pu.DetalleCompraNav)
               .HasForeignKey(pu => pu.IdDetalleCompra)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
