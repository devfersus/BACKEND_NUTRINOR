using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Inventario.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Inventario.Catalogos_.Web.Infraestructura.Persistencia;

public class VarianteConfiguration : IEntityTypeConfiguration<Variante>
{
    public void Configure(EntityTypeBuilder<Variante> builder)
    {
        builder.ToTable("variante");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
               .HasColumnName("id_variante")
               .UseIdentityColumn();

        builder.Property(x => x.Nombre)
               .HasColumnName("descripcion")
               .HasMaxLength(40)
               .IsRequired();

        builder.Property(x => x.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(x => x.Nombre).IsUnique();

        builder.HasMany(x => x.Valores)
               .WithOne(v => v.VarianteNav)
               .HasForeignKey(v => v.IdVariante)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
