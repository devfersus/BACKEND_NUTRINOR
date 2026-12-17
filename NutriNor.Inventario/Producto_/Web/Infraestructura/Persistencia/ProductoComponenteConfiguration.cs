using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoComponenteConfiguration : IEntityTypeConfiguration<ProductoComponente>
{
    public void Configure(EntityTypeBuilder<ProductoComponente> builder)
    {
        builder.ToTable("producto_componente");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_componente")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.IdComponente)
               .HasColumnName("id_producto_insumo")
               .IsRequired();

        builder.Property(x => x.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.HasIndex(x => new { x.IdProducto, x.IdComponente }).IsUnique();

        // FK al producto componente (auto-referencia)
        builder.HasOne<Producto>()
               .WithMany()
               .HasForeignKey(x => x.IdComponente)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
