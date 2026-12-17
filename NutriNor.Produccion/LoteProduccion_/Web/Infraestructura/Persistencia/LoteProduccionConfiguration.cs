using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Persistencia;

public class LoteProduccionConfiguration : IEntityTypeConfiguration<LoteProduccion>
{
    public void Configure(EntityTypeBuilder<LoteProduccion> builder)
    {
        builder.ToTable("lote_produccion");

        builder.HasKey(l => l.IdLoteProduccion);
        builder.Property(l => l.IdLoteProduccion)
               .HasColumnName("id_lote_produccion");

        builder.Property(l => l.NumeroLote)
               .HasColumnName("numero_lote")
               .HasMaxLength(30)
               .IsRequired();

        builder.HasIndex(l => l.NumeroLote)
               .IsUnique();

        builder.Property(l => l.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(l => l.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(l => l.CantidadPlanificada)
               .HasColumnName("cantidad_planificada")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(l => l.CantidadProducida)
               .HasColumnName("cantidad_producida")
               .HasColumnType("numeric(12,4)")
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(l => l.FechaInicio)
               .HasColumnName("fecha_inicio")
               .IsRequired();

        builder.Property(l => l.FechaFin)
               .HasColumnName("fecha_fin");

        builder.Property(l => l.CostoTotal)
               .HasColumnName("costo_total")
               .HasColumnType("numeric(14,2)")
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(l => l.Estado)
               .HasColumnName("estado")
               .HasMaxLength(12)
               .HasDefaultValue("PLANIFICADO")
               .IsRequired();

        builder.Property(l => l.Observacion)
               .HasColumnName("observacion")
               .HasMaxLength(400);

        builder.Property(l => l.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(l => l.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        // Relación 1:N con PasoProduccion (CASCADE configurado en la BD)
        builder.HasMany(l => l.Pasos)
               .WithOne(p => p.LoteProduccionNav)
               .HasForeignKey(p => p.IdLoteProduccion)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
