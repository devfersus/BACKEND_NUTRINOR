using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Compras.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Compras.Catalogos_.Web.Infraestructura.Persistencia;

public class ConfiguracionAbastecimientoConfiguration : IEntityTypeConfiguration<ConfiguracionAbastecimiento>
{
    public void Configure(EntityTypeBuilder<ConfiguracionAbastecimiento> builder)
    {
        builder.ToTable("configuracion_abastecimiento");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_configuracion_abastecimiento");

        builder.Property(c => c.Periodo)
               .HasColumnName("periodo")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(c => c.DiasDisponibles)
               .HasColumnName("dias_disponibles")
               .IsRequired();
    }
}
