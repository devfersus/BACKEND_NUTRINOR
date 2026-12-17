using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.Catalogos_.Web.Infraestructura.Persistencia;

public class MotivoMovimientoConfiguration : IEntityTypeConfiguration<MotivoMovimiento>
{
    public void Configure(EntityTypeBuilder<MotivoMovimiento> builder)
    {
        builder.ToTable("motivo_movimiento");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
               .HasColumnName("id_motivo_movimiento");

        builder.Property(m => m.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(m => m.IdTipoOperacion)
               .HasColumnName("id_tipo_operacion")
               .IsRequired();

        builder.Property(m => m.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasIndex(m => m.Nombre).IsUnique();

        builder.HasOne(m => m.TipoOperacionNav)
               .WithMany()
               .HasForeignKey(m => m.IdTipoOperacion)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
