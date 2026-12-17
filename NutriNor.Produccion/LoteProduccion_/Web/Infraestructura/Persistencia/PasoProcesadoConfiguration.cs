using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Produccion.LoteProduccion_.Web.Dominio.Entidad;

namespace NutriNor.Produccion.LoteProduccion_.Web.Infraestructura.Persistencia;

public class PasoProcesadoConfiguration : IEntityTypeConfiguration<PasoProductoProcesado>
{
    public void Configure(EntityTypeBuilder<PasoProductoProcesado> builder)
    {
        builder.ToTable("paso_producto_procesado");

        builder.HasKey(pp => pp.IdPasoProductoProcesado);
        builder.Property(pp => pp.IdPasoProductoProcesado)
               .HasColumnName("id_paso_producto_procesado");

        builder.Property(pp => pp.IdPasoProduccion)
               .HasColumnName("id_paso_produccion")
               .IsRequired();

        builder.Property(pp => pp.IdProducto)
               .HasColumnName("id_producto")
               .IsRequired();

        builder.Property(pp => pp.IdAlmacen)
               .HasColumnName("id_almacen")
               .IsRequired();

        builder.Property(pp => pp.IdUnidadMedida)
               .HasColumnName("id_unidad_medida")
               .IsRequired();

        builder.Property(pp => pp.Cantidad)
               .HasColumnName("cantidad")
               .HasColumnType("numeric(12,4)")
               .IsRequired();

        builder.Property(pp => pp.IdProductoLote)
               .HasColumnName("id_producto_lote");

        builder.HasOne(pp => pp.PasoProduccionNav)
               .WithMany()
               .HasForeignKey(pp => pp.IdPasoProduccion);
    }
}
