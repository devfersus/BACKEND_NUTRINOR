using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Infraestructura.Persistencia;

public class TransferenciaConfiguration : IEntityTypeConfiguration<Transferencia>
{
    public void Configure(EntityTypeBuilder<Transferencia> builder)
    {
        builder.ToTable("transferencia");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
               .HasColumnName("id_transferencia");

        builder.Property(t => t.IdCuentaOrigen)
               .HasColumnName("id_cuenta_origen");

        builder.Property(t => t.IdCuentaDestino)
               .HasColumnName("id_cuenta_destino")
               .IsRequired();

        builder.Property(t => t.MontoSalida)
               .HasColumnName("monto_salida")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(t => t.MontoLlegada)
               .HasColumnName("monto_llegada")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(t => t.Fecha)
               .HasColumnName("fecha")
               .IsRequired();

        builder.Property(t => t.Glosa)
               .HasColumnName("glosa")
               .HasMaxLength(200);

        builder.Property(t => t.IdCaja)
               .HasColumnName("id_caja");

        builder.Property(t => t.IdUsuario)
               .HasColumnName("id_usuario");
    }
}
