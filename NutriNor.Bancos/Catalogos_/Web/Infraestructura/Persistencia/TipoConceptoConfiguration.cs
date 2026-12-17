using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Persistencia;

public class TipoConceptoConfiguration : IEntityTypeConfiguration<TipoConcepto>
{
    public void Configure(EntityTypeBuilder<TipoConcepto> builder)
    {
        builder.ToTable("tipo_concepto");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_tipo_concepto");

        builder.Property(t => t.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(40)
               .IsRequired();

        builder.HasIndex(t => t.Nombre).IsUnique();
    }
}
