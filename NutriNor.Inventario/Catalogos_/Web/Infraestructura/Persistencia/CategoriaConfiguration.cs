using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("categoria");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_categoria")
               .UseIdentityColumn();

        builder.Property(x => x.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(x => x.Descripcion).IsUnique();
    }
}
