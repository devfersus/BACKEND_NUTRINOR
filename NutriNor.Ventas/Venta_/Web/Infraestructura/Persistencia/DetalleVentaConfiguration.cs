using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Venta_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Venta_.Web.Infraestructura.Persistencia;

public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("detalle_venta");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_venta");

        builder.Property(d => d.IdVenta)
               .HasColumnName("id_venta")
               .IsRequired();

        builder.Property(d => d.NumeroItem)
               .HasColumnName("numero_item")
               .IsRequired();

        builder.Property(d => d.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(d => d.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(d => d.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(d => d.IdAfectacionIgv)
               .HasColumnName("id_afectacion_igv")
               .IsRequired();

        builder.Property(d => d.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.CantidadBase)
               .HasColumnName("cantidad_base")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(d => d.PrecioUnitario)
               .HasColumnName("precio_unitario")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.TipoDescuento)
               .HasColumnName("tipo_descuento")
               .HasColumnType("char(1)")
               .IsRequired();

        builder.Property(d => d.ValorDescuento)
               .HasColumnName("valor_descuento")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(d => d.Descuento)
               .HasColumnName("descuento")
               .HasColumnType("numeric(14,2)")
               .HasComputedColumnSql(
                   "round(CASE WHEN tipo_descuento = 'P' THEN cantidad * precio_unitario * valor_descuento / 100 ELSE valor_descuento END, 2)",
                   stored: true)
               .ValueGeneratedOnAddOrUpdate();

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(d => d.Importe)
               .HasColumnName("importe")
               .HasColumnType("numeric(14,2)")
               .HasComputedColumnSql(
                   "round(cantidad * precio_unitario - CASE WHEN tipo_descuento = 'P' THEN cantidad * precio_unitario * valor_descuento / 100 ELSE valor_descuento END, 2)",
                   stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(d => d.CostoUnitario)
               .HasColumnName("costo_unitario")
               .HasColumnType("numeric(14,6)");

        builder.Property(d => d.IdProductoLote)
               .HasColumnName("id_producto_lote");

        builder.HasIndex(d => new { d.IdVenta, d.NumeroItem })
               .IsUnique()
               .HasDatabaseName("uq_detalle_venta");
    }
}
