using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NutriNor.Caja.Caja_.Web.Infraestructura.Persistencia;

public class CajaConfiguration : IEntityTypeConfiguration<Dominio.Entidad.Caja>
{
    public void Configure(EntityTypeBuilder<Dominio.Entidad.Caja> builder)
    {
        builder.ToTable("caja");

        builder.HasKey(c => c.IdCaja);
        builder.Property(c => c.IdCaja)
               .HasColumnName("id_caja");

        builder.Property(c => c.IdUsuario)
               .HasColumnName("id_usuario")
               .IsRequired();

        builder.Property(c => c.IdEmpleado)
               .HasColumnName("id_empleado");

        builder.Property(c => c.IdCuenta)
               .HasColumnName("id_cuenta")
               .IsRequired()
               .HasDefaultValue(1);

        builder.Property(c => c.IdCajaAnterior)
               .HasColumnName("id_caja_anterior");

        builder.Property(c => c.FechaApertura)
               .HasColumnName("fecha_apertura")
               .IsRequired();

        builder.Property(c => c.FechaCierre)
               .HasColumnName("fecha_cierre");

        builder.Property(c => c.MontoAnterior)
               .HasColumnName("monto_anterior")
               .HasColumnType("numeric(14,2)")
               .IsRequired()
               .HasDefaultValue(0m);

        builder.Property(c => c.MontoInicial)
               .HasColumnName("monto_inicial")
               .HasColumnType("numeric(14,2)")
               .IsRequired()
               .HasDefaultValue(0m);

        builder.Property(c => c.MontoSistema)
               .HasColumnName("monto_sistema")
               .HasColumnType("numeric(14,2)");

        builder.Property(c => c.MontoContado)
               .HasColumnName("monto_contado")
               .HasColumnType("numeric(14,2)");

        // Columna GENERATED ALWAYS AS (monto_contado - monto_sistema) STORED
        builder.Property(c => c.Diferencia)
               .HasColumnName("diferencia")
               .HasColumnType("numeric(14,2)")
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(c => c.IdMovimientoApertura)
               .HasColumnName("id_movimiento_apertura");

        builder.Property(c => c.IdMovimientoAjuste)
               .HasColumnName("id_movimiento_ajuste");

        builder.Property(c => c.Estado)
               .HasColumnName("estado")
               .HasColumnType("varchar(10)")
               .IsRequired()
               .HasDefaultValue("ABIERTA");

        builder.Property(c => c.Observacion)
               .HasColumnName("observacion")
               .HasColumnType("text");

        // Auto-referencia caja_anterior
        builder.HasOne<Dominio.Entidad.Caja>()
               .WithMany()
               .HasForeignKey(c => c.IdCajaAnterior)
               .OnDelete(DeleteBehavior.Restrict);

        // Colección de cambios de monto
        builder.HasMany(c => c.CambiosMonto)
               .WithOne(cm => cm.CajaNav)
               .HasForeignKey(cm => cm.IdCaja)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
