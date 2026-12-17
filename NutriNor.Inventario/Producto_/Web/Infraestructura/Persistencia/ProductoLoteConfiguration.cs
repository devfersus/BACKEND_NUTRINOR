using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoLoteConfiguration : IEntityTypeConfiguration<ProductoLote>
{
    public void Configure(EntityTypeBuilder<ProductoLote> builder)
    {
        builder.ToTable("producto_lote");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_lote")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(x => x.CodigoLote)
               .HasColumnName("codigo_lote")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(x => x.FechaVencimiento)
               .HasColumnName("fecha_vencimiento");

        builder.Property(x => x.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(x => new { x.IdProducto, x.IdAlmacen, x.CodigoLote }).IsUnique();
    }
}
