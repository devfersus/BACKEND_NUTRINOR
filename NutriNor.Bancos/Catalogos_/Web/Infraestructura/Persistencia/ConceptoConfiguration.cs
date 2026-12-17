using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.Catalogos_.Web.Infraestructura.Persistencia;

public class ConceptoConfiguration : IEntityTypeConfiguration<Concepto>
{
    public void Configure(EntityTypeBuilder<Concepto> builder)
    {
        builder.ToTable("concepto");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_concepto");

        builder.Property(c => c.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(c => c.IdTipoConcepto)
               .HasColumnName("id_tipo_concepto")
               .IsRequired();

        builder.Property(c => c.Pide)
               .HasColumnName("pide")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(c => c.EsSistema)
               .HasColumnName("es_sistema")
               .IsRequired();

        builder.Property(c => c.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(c => c.Nombre).IsUnique();

        builder.HasOne(c => c.TipoConceptoNav)
               .WithMany()
               .HasForeignKey(c => c.IdTipoConcepto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
