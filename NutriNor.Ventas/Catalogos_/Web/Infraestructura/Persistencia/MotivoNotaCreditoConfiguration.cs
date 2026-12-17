using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Persistencia;

public class MotivoNotaCreditoConfiguration : IEntityTypeConfiguration<MotivoNotaCredito>
{
    public void Configure(EntityTypeBuilder<MotivoNotaCredito> builder)
    {
        builder.ToTable("motivo_nota_credito");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_motivo_nota_credito");

        builder.Property(m => m.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(m => m.CodigoSunat)
               .HasColumnName("codigo_sunat")
               .HasMaxLength(5);

        builder.Property(m => m.DevuelveStock)
               .HasColumnName("devuelve_stock")
               .IsRequired();

        builder.Property(m => m.Activo)
               .HasColumnName("activo")
               .IsRequired();
    }
}
