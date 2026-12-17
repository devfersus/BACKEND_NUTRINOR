using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Descuento_.Web.Infraestructura.Persistencia;

public class DescuentoProductoConfiguration : IEntityTypeConfiguration<DescuentoProducto>
{
    public void Configure(EntityTypeBuilder<DescuentoProducto> builder)
    {
        builder.ToTable("descuento_producto");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_descuento_producto")
               .UseIdentityColumn();

        builder.Property(x => x.IdDescuento)
               .HasColumnName("id_descuento")
               .IsRequired();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.HasIndex(x => new { x.IdDescuento, x.IdProducto }).IsUnique();
    }
}
