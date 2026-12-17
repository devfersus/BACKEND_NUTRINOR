using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Caja.Caja_.Web.Dominio.Entidad;

namespace NutriNor.Caja.Caja_.Web.Infraestructura.Persistencia;

public class CajaCambioMontoConfiguration : IEntityTypeConfiguration<CajaCambioMonto>
{
    public void Configure(EntityTypeBuilder<CajaCambioMonto> builder)
    {
        builder.ToTable("caja_cambio_monto");

        builder.HasKey(cm => cm.IdCajaCambioMonto);
        builder.Property(cm => cm.IdCajaCambioMonto)
               .HasColumnName("id_caja_cambio_monto");

        builder.Property(cm => cm.IdCaja)
               .HasColumnName("id_caja")
               .IsRequired();

        builder.Property(cm => cm.MontoOriginal)
               .HasColumnName("monto_original")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(cm => cm.NuevoMonto)
               .HasColumnName("nuevo_monto")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(cm => cm.IdUsuario)
               .HasColumnName("id_usuario");

        builder.Property(cm => cm.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.HasOne(cm => cm.CajaNav)
               .WithMany()
               .HasForeignKey(cm => cm.IdCaja);
    }
}
