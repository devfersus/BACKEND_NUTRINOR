using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Catalogos_.Web.Infraestructura.Persistencia;

public class ProductoAbastecimientoConfiguration : IEntityTypeConfiguration<ProductoAbastecimiento>
{
    public void Configure(EntityTypeBuilder<ProductoAbastecimiento> builder)
    {
        builder.ToTable("producto_abastecimiento");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnName("id_producto_abastecimiento")
               .ValueGeneratedOnAdd();

        builder.Property(p => p.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(p => p.PeriodosOptimos)
               .HasColumnName("periodos_optimos")
               .HasColumnType("numeric(6,2)")
               .IsRequired();

        builder.HasIndex(p => p.IdProducto).IsUnique();
    }
}
