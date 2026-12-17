using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Almacen.TomaInventario_.Web.Dominio.Entidad;

namespace NutriNor.Almacen.TomaInventario_.Web.Infraestructura.Persistencia;

public class TomaInventarioConfiguration : IEntityTypeConfiguration<TomaInventario>
{
    public void Configure(EntityTypeBuilder<TomaInventario> builder)
    {
        builder.ToTable("toma_inventario");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_toma_inventario");

        builder.Property(t => t.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(t => t.FechaInicio)
               .HasColumnName("fecha_inicio")
               .IsRequired();

        builder.Property(t => t.FechaFin)
               .HasColumnName("fecha_fin");

        builder.Property(t => t.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(t => t.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(t => t.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(t => t.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.HasMany(t => t.Detalles)
               .WithOne(d => d.TomaInventarioNav)
               .HasForeignKey(d => d.IdTomaInventario)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Historial)
               .WithOne(h => h.TomaInventarioNav)
               .HasForeignKey(h => h.IdTomaInventario)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
