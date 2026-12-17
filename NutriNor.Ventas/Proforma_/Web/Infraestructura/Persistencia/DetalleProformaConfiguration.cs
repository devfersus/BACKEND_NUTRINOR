using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Proforma_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Proforma_.Web.Infraestructura.Persistencia;

public class DetalleProformaConfiguration : IEntityTypeConfiguration<DetalleProforma>
{
    public void Configure(EntityTypeBuilder<DetalleProforma> builder)
    {
        builder.ToTable("detalle_proforma");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
               .HasColumnName("id_detalle_proforma")
               .UseIdentityColumn();

        builder.Property(d => d.IdProforma)
               .HasColumnName("id_proforma")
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

        builder.Property(d => d.PrecioUnitario)
               .HasColumnName("precio_unitario")
               .HasColumnType("numeric(14,4)")
               .IsRequired();

        builder.Property(d => d.Descuento)
               .HasColumnName("descuento")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        // GENERATED ALWAYS AS → solo lectura
        builder.Property(d => d.Importe)
               .HasColumnName("importe")
               .HasColumnType("numeric(14,2)")
               .HasComputedColumnSql("round(cantidad * precio_unitario - descuento, 2)", stored: true)
               .ValueGeneratedOnAddOrUpdate();

        builder.HasIndex(d => new { d.IdProforma, d.NumeroItem }).IsUnique();

        builder.HasOne(d => d.ProformaNav)
               .WithMany()
               .HasForeignKey(d => d.IdProforma);
    }
}
