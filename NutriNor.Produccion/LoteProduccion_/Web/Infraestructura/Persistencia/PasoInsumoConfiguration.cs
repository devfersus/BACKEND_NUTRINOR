using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Persistencia;

public class PasoInsumoConfiguration : IEntityTypeConfiguration<PasoInsumo>
{
    public void Configure(EntityTypeBuilder<PasoInsumo> builder)
    {
        builder.ToTable("paso_insumo");

        builder.HasKey(i => i.IdPasoInsumo);
        builder.Property(i => i.IdPasoInsumo)
               .HasColumnName("id_paso_insumo");

        builder.Property(i => i.IdPasoProduccion)
               .HasColumnName("id_paso_produccion")
               .IsRequired();

        builder.Property(i => i.Descripcion)
               .HasColumnName("descripcion")
               .HasMaxLength(120)
               .IsRequired();

        builder.Property(i => i.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .HasDefaultValue(1)
               .IsRequired();

        builder.Property(i => i.CostoUnitario)
               .HasColumnName("costo_unitario")
               .HasColumnType("numeric(14,6)")
               .HasDefaultValue(0)
               .IsRequired();

        builder.HasOne(i => i.PasoProduccionNav)
               .WithMany()
               .HasForeignKey(i => i.IdPasoProduccion);
    }
}
