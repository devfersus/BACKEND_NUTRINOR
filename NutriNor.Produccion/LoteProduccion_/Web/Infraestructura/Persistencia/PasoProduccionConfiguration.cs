using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Persistencia;

public class PasoProduccionConfiguration : IEntityTypeConfiguration<PasoProduccion>
{
    public void Configure(EntityTypeBuilder<PasoProduccion> builder)
    {
        builder.ToTable("paso_produccion");

        builder.HasKey(p => p.IdPasoProduccion);
        builder.Property(p => p.IdPasoProduccion)
               .HasColumnName("id_paso_produccion");

        builder.Property(p => p.IdLoteProduccion)
               .HasColumnName("id_lote_produccion")
               .IsRequired();

        builder.Property(p => p.NumeroPaso)
               .HasColumnName("numero_paso")
               .HasDefaultValue((short)1)
               .IsRequired();

        builder.Property(p => p.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(p => p.Descripcion)
               .HasColumnName("descripcion");

        builder.Property(p => p.FechaInicio)
               .HasColumnName("fecha_inicio");

        builder.Property(p => p.FechaFin)
               .HasColumnName("fecha_fin");

        builder.Property(p => p.Estado)
               .HasColumnName("estado")
               .HasMaxLength(12)
               .HasDefaultValue("PENDIENTE")
               .IsRequired();

        builder.Property(p => p.IdUsuario)
               .HasColumnName("id_usuario");

        // Restricción de unicidad compuesta (lote + número de paso)
        builder.HasIndex(p => new { p.IdLoteProduccion, p.NumeroPaso })
               .IsUnique()
               .HasDatabaseName("uq_paso");

        // Relaciones 1:N con las tablas hijo (CASCADE en BD)
        builder.HasMany(p => p.MateriasPrimas)
               .WithOne(mp => mp.PasoProduccionNav)
               .HasForeignKey(mp => mp.IdPasoProduccion)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Insumos)
               .WithOne(i => i.PasoProduccionNav)
               .HasForeignKey(i => i.IdPasoProduccion)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.ProductosProcesados)
               .WithOne(pp => pp.PasoProduccionNav)
               .HasForeignKey(pp => pp.IdPasoProduccion)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
