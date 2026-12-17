using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Compra_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Compra_.Web.Infraestructura.Persistencia;

public class DetalleCompraPrecioUnidadConfiguration : IEntityTypeConfiguration<DetalleCompraPrecioUnidad>
{
    public void Configure(EntityTypeBuilder<DetalleCompraPrecioUnidad> builder)
    {
        builder.ToTable("detalle_compra_precio_unidad");

        builder.HasKey(pu => pu.Id);
        builder.Property(pu => pu.Id)
               .HasColumnName("id_detalle_compra_precio_unidad")
               .ValueGeneratedOnAdd();

        builder.Property(pu => pu.IdDetalleCompra)
               .HasColumnName("id_detalle_compra")
               .IsRequired();

        builder.Property(pu => pu.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(pu => pu.PrecioVenta)
               .HasColumnName("precio_venta")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(pu => new { pu.IdDetalleCompra, pu.IdUnidadMedida })
               .IsUnique()
               .HasDatabaseName("uq_detalle_compra_precio_unidad");

        // Relación configurada desde DetalleCompraConfiguration (HasMany → PreciosUnidad)
    }
}
