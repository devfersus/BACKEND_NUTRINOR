using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Persistencia;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("rol");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
               .HasColumnName("id_rol");

        builder.Property(r => r.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(50)
               .IsRequired();

        builder.HasIndex(r => r.Nombre)
               .IsUnique();

        builder.Property(r => r.Activo)
               .HasColumnName("activo")
               .IsRequired();
    }
}
