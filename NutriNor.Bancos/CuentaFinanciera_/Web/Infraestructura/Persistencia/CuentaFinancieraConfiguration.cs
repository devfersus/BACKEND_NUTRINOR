using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutriNor.Bancos.CuentaFinanciera_.Web.Dominio.Entidad;

namespace NutriNor.Bancos.CuentaFinanciera_.Web.Infraestructura.Persistencia;

public class CuentaFinancieraConfiguration : IEntityTypeConfiguration<CuentaFinanciera>
{
    public void Configure(EntityTypeBuilder<CuentaFinanciera> builder)
    {
        builder.ToTable("cuenta_financiera");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
               .HasColumnName("id_cuenta");

        builder.Property(c => c.Nombre)
               .HasColumnName("nombre")
               .HasMaxLength(80)
               .IsRequired();

        builder.Property(c => c.IdTipoCuenta)
               .HasColumnName("id_tipo_cuenta")
               .IsRequired();

        builder.Property(c => c.IdMoneda)
               .HasColumnName("id_moneda")
               .IsRequired();

        builder.Property(c => c.NumeroCuenta)
               .HasColumnName("numero_cuenta")
               .HasMaxLength(30);

        builder.Property(c => c.SaldoInicial)
               .HasColumnName("saldo_inicial")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.SaldoActual)
               .HasColumnName("saldo_actual")
               .HasColumnType("numeric(14,2)")
               .IsRequired();

        builder.Property(c => c.Activo)
               .HasColumnName("activo")
               .IsRequired();

        builder.HasOne(c => c.BilleteraDigitalNav)
               .WithOne(b => b.CuentaNav)
               .HasForeignKey<BilleteraDigital>(b => b.IdCuenta)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
