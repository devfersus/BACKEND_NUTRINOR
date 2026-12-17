using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoHistorialPrecioConfiguration : IEntityTypeConfiguration<ProductoHistorialPrecio>
{
    public void Configure(EntityTypeBuilder<ProductoHistorialPrecio> builder)
    {
        builder.ToTable("producto_historial_precio");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_historial_precio")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.PrecioVentaAnterior)
               .HasColumnName("precio_venta_anterior")
               .HasColumnType("numeric(12,4)");

        builder.Property(x => x.PrecioVentaNuevo)
               .HasColumnName("precio_venta_nuevo")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(x => x.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.Property(x => x.IdUsuario)
               .HasColumnName("id_usuario");
    }
}
