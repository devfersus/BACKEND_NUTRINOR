using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoPrecioAlmacenConfiguration : IEntityTypeConfiguration<ProductoPrecioAlmacen>
{
    public void Configure(EntityTypeBuilder<ProductoPrecioAlmacen> builder)
    {
        builder.ToTable("producto_precio_almacen");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_precio_almacen")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(x => x.PrecioVenta)
               .HasColumnName("precio_venta")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(x => new { x.IdProducto, x.IdAlmacen }).IsUnique();
    }
}
