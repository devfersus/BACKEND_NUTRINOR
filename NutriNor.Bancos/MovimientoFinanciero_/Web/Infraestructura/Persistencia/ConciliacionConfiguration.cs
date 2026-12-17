using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.MovimientoFinanciero_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.MovimientoFinanciero_.Web.Infraestructura.Persistencia;

public class ConciliacionConfiguration : IEntityTypeConfiguration<Conciliacion>
{
    public void Configure(EntityTypeBuilder<Conciliacion> builder)
    {
        builder.ToTable("conciliacion");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_conciliacion");

        builder.Property(c => c.IdCuenta)
               .HasColumnName("id_cuenta")
               .IsRequired();

        builder.Property(c => c.FechaInicio)
               .HasColumnName("fecha_inicio")
               .IsRequired();

        builder.Property(c => c.FechaFin)
               .HasColumnName("fecha_fin")
               .IsRequired();

        builder.Property(c => c.SaldoBanco)
               .HasColumnName("saldo_banco")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.SaldoSistema)
               .HasColumnName("saldo_sistema")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        // GENERATED ALWAYS AS (saldo_banco - saldo_sistema) STORED → solo lectura
        builder.Property(c => c.Diferencia)
               .HasColumnName("diferencia")
               .HasColumnType("numeric(14,2)")
               .ValueGeneratedOnAddOrUpdate();

        builder.Property(c => c.Estado)
               .HasColumnName("estado")
               .HasMaxLength(10)
               .IsRequired();

        builder.Property(c => c.FechaRegistro)
               .HasColumnName("fecha_registro")
               .IsRequired();

        builder.Property(c => c.IdUsuario)
               .HasColumnName("id_usuario");
    }
}
