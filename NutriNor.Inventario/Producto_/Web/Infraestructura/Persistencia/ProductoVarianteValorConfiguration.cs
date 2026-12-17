using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Producto_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Producto_.Web.Infraestructura.Persistencia;

public class ProductoVarianteValorConfiguration : IEntityTypeConfiguration<ProductoVarianteValor>
{
    public void Configure(EntityTypeBuilder<ProductoVarianteValor> builder)
    {
        builder.ToTable("producto_variante_valor");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_producto_variante_valor")
               .UseIdentityColumn();

        builder.Property(x => x.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(x => x.IdVarianteValor)
               .HasColumnName("id_variante_valor")
               .IsRequired();

        builder.HasIndex(x => new { x.IdProducto, x.IdVarianteValor }).IsUnique();
    }
}
