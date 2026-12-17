using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoPrecioUnidadConfiguration : IEntityTypeConfiguration<ProductoPrecioUnidad>
{
    public void Configure(EntityTypeBuilder<ProductoPrecioUnidad> builder)
    {
        builder.ToTable("producto_precio_unidad");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_precio_unidad")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(x => x.Factor)
               .HasColumnName("factor")
               .HasColumnType("numeric(12,6)")
               .IsRequired();

        builder.Property(x => x.PrecioVenta)
               .HasColumnName("precio_venta")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(x => new { x.IdProducto, x.IdUnidadMedida }).IsUnique();
    }
}
