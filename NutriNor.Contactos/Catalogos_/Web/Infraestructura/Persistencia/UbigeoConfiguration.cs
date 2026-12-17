using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Infraestructura.Persistencia;

public class UbigeoConfiguration : IEntityTypeConfiguration<Ubigeo>
{
    public void Configure(EntityTypeBuilder<Ubigeo> builder)
    {
        builder.ToTable("ubigeo");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
               .HasColumnName("id_ubigeo")
               .HasColumnType("char(6)");

        builder.Property(u => u.Departamento)
               .HasColumnName("departamento")
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(u => u.Provincia)
               .HasColumnName("provincia")
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(u => u.Distrito)
               .HasColumnName("distrito")
               .HasMaxLength(80)
               .IsRequired();
    }
}
