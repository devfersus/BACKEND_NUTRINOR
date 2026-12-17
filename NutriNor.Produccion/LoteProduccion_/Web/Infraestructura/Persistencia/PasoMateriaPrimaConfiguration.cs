using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Persistencia;

public class PasoMateriaPrimaConfiguration : IEntityTypeConfiguration<PasoMateriaPrima>
{
    public void Configure(EntityTypeBuilder<PasoMateriaPrima> builder)
    {
        builder.ToTable("paso_materia_prima");

        builder.HasKey(mp => mp.IdPasoMateriaPrima);
        builder.Property(mp => mp.IdPasoMateriaPrima)
               .HasColumnName("id_paso_materia_prima");

        builder.Property(mp => mp.IdPasoProduccion)
               .HasColumnName("id_paso_produccion")
               .IsRequired();

        builder.Property(mp => mp.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(mp => mp.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(mp => mp.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(mp => mp.CantidadPlanificada)
               .HasColumnName("cantidad_planificada")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(mp => mp.CantidadUsada)
               .HasColumnName("cantidad_usada")
               .HasColumnType("numeric(12,4)")
               .HasDefaultValue(0)
               .IsRequired();

        builder.Property(mp => mp.CostoUnitario)
               .HasColumnName("costo_unitario")
               .HasColumnType("numeric(14,6)")
               .HasDefaultValue(0)
               .IsRequired();

        builder.HasOne(mp => mp.PasoProduccionNav)
               .WithMany()
               .HasForeignKey(mp => mp.IdPasoProduccion);
    }
}
