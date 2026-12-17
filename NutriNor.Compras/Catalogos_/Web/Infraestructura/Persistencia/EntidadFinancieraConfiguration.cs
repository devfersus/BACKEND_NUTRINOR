using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Catalogos_.Web.Infraestructura.Persistencia;

public class EntidadFinancieraConfiguration : IEntityTypeConfiguration<EntidadFinanciera>
{
    public void Configure(EntityTypeBuilder<EntidadFinanciera> builder)
    {
        builder.ToTable("entidad_financiera");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
               .HasColumnName("id_entidad_financiera")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(120)
               .IsRequired();

        builder.Property(e => e.Ruc)
               .HasColumnName("ruc")
               .HasMaxLength(11);

        builder.Property(e => e.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(e => e.Nombre).IsUnique();
    }
}
