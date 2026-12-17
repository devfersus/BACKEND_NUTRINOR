using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Descuento_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Descuento_.Web.Infraestructura.Persistencia;

public class DescuentoCategoriaConfiguration : IEntityTypeConfiguration<DescuentoCategoria>
{
    public void Configure(EntityTypeBuilder<DescuentoCategoria> builder)
    {
        builder.ToTable("descuento_categoria");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_descuento_categoria")
               .UseIdentityColumn();

        builder.Property(x => x.IdDescuento)
               .HasColumnName("id_descuento")
               .IsRequired();

        builder.Property(x => x.IdCategoria)
               .HasColumnName("id_categoria")
               .IsRequired();

        builder.HasIndex(x => new { x.IdDescuento, x.IdCategoria }).IsUnique();
    }
}
