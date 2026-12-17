using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Ventas.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Ventas.Catalogos_.Web.Infraestructura.Persistencia;

public class SerieConfiguration : IEntityTypeConfiguration<Serie>
{
    public void Configure(EntityTypeBuilder<Serie> builder)
    {
        builder.ToTable("serie");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
               .HasColumnName("id_serie");

        builder.Property(s => s.SerieNombre)
               .HasColumnName("serie")
               .HasMaxLength(4)
               .IsRequired();

        builder.Property(s => s.IdTipoComprobante)
               .HasColumnName("id_tipo_comprobante")
               .IsRequired();

        builder.Property(s => s.Correlativo)
               .HasColumnName("correlativo")
               .IsRequired();

        builder.Property(s => s.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(s => s.SerieNombre)
               .IsUnique();

        builder.HasOne(s => s.TipoComprobanteNav)
               .WithMany()
               .HasForeignKey(s => s.IdTipoComprobante)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
