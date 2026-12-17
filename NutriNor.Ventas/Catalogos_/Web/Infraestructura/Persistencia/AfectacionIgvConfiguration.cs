using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Persistencia;

public class AfectacionIgvConfiguration : IEntityTypeConfiguration<AfectacionIgv>
{
    public void Configure(EntityTypeBuilder<AfectacionIgv> builder)
    {
        builder.ToTable("afectacion_igv");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
               .HasColumnName("id_afectacion_igv");

        builder.Property(a => a.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(60)
               .IsRequired();

        builder.Property(a => a.IdTipoImpuesto)
               .HasColumnName("id_tipo_impuesto")
               .IsRequired();

        builder.Property(a => a.EsGratuito)
               .HasColumnName("es_gratuito")
               .IsRequired();

        builder.Property(a => a.CodigoSunat)
               .HasColumnName("codigo_sunat")
               .HasMaxLength(5);
    }
}
